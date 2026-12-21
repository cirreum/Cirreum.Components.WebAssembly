namespace Cirreum.Components;

using Cirreum.ExpressionBuilder;
using Cirreum.ExpressionBuilder.Interfaces;
using Cirreum.Extensions;
using System;
using System.Globalization;

/// <summary>
/// The filter for a <see cref="Guid"/>, <see cref="char"/>, <see cref="DateOnly"/>, <see cref="TimeOnly"/> or
/// <see cref="TimeSpan"/> column. Values are written and read without regard to culture, as the browser's inputs expect.
/// </summary>
public partial class DataGridColumnFilterValue<TData> {

	private Type _type = default!;

	public string FilterValue { get; set; } = "";

	public string FilterValue2 { get; set; } = "";

	private string InputType => this._type == typeof(DateOnly) ? "date" : this._type == typeof(TimeOnly) ? "time" : "text";

	private string? Step => this._type == typeof(TimeOnly) ? "1" : null;

	private int? MaxLength => this._type == typeof(char) ? 1 : null;

	protected override void OnInitialized() {
		base.OnInitialized();

		var type = this.Column.Type?.GetNonNullableType();
		if (type is null || !IsHandled(type)) {
			return;
		}

		this._type = type;
		this.Column.FilterControl = this;

		if (this.Column.IsFiltered && this.Column.Filter is not null) {
			this.Operation = this.Column.Filter.Operator;
			this.FilterValue = Format(this.Column.Filter.Value);
			this.FilterValue2 = Format(this.Column.Filter.Value2);
		} else if (type == typeof(DateOnly) || type == typeof(TimeOnly) || type == typeof(TimeSpan)) {
			this.FilterValue = Format(this.Column.ColumnMinValue());
			this.FilterValue2 = Format(this.Column.ColumnMaxValue());
		}
	}

	internal static bool IsHandled(Type type) =>
		type == typeof(Guid)
		|| type == typeof(char)
		|| type == typeof(DateOnly)
		|| type == typeof(TimeOnly)
		|| type == typeof(TimeSpan);

	private static string Format(object? value) => value switch {
		DateOnly d => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
		TimeOnly t => t.ToString("HH:mm:ss", CultureInfo.InvariantCulture),
		TimeSpan s => s.ToString("c", CultureInfo.InvariantCulture),
		IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
		null => "",
		_ => value.ToString() ?? ""
	};

	internal override IFilterStatement? GetFilter() {
		if (this.Operation is null) {
			return null;
		}
		return this._type switch {
			_ when this._type == typeof(Guid) => this.Create<Guid>(Guid.TryParse),
			_ when this._type == typeof(char) => this.Create<char>(TryParseChar),
			_ when this._type == typeof(DateOnly) => this.Create<DateOnly>(TryParseDateOnly),
			_ when this._type == typeof(TimeOnly) => this.Create<TimeOnly>(TryParseTimeOnly),
			_ when this._type == typeof(TimeSpan) => this.Create<TimeSpan>(TryParseTimeSpan),
			_ => null
		};
	}

	private delegate bool TryParse<T>(string text, out T value);

	// A value that the operation needs but that is blank or cannot be read gives no filter.
	private IFilterStatement? Create<T>(TryParse<T> parse) where T : struct {
		T? value = null;
		T? value2 = null;
		if (this.Operation.NumberOfValues > 0) {
			if (!parse(this.FilterValue.Trim(), out var v)) {
				return null;
			}
			value = v;
		}
		if (this.Operation.NumberOfValues > 1) {
			if (!parse(this.FilterValue2.Trim(), out var v2)) {
				return null;
			}
			value2 = v2;
		}
		if (Nullable.GetUnderlyingType(this.Column.Type) is not null) {
			return new FilterStatement<T?>(this.Column.Field, this.Operation, value, value2, this.Connector);
		}
		return new FilterStatement<T>(this.Column.Field, this.Operation, value ?? default, value2 ?? default, this.Connector);
	}

	private static bool TryParseChar(string text, out char value) {
		value = text.Length == 1 ? text[0] : default;
		return text.Length == 1;
	}

	private static bool TryParseDateOnly(string text, out DateOnly value) =>
		DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out value);

	private static bool TryParseTimeOnly(string text, out TimeOnly value) =>
		TimeOnly.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out value);

	private static bool TryParseTimeSpan(string text, out TimeSpan value) =>
		TimeSpan.TryParse(text, CultureInfo.InvariantCulture, out value);

}
