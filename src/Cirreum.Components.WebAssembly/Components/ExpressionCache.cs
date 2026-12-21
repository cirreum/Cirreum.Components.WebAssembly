namespace Cirreum.Components;

using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

internal static class ExpressionCache<T> {

	private static readonly ConcurrentDictionary<string, ExpressionFuncItem> expressionCache
		= new ConcurrentDictionary<string, ExpressionFuncItem>();

	public static Expression<Func<T, object>> GetPropertyExpression(string propertyName) {

		var exp = expressionCache.GetOrAdd(propertyName, (key) => {

			var type = typeof(T);
			var param = Expression.Parameter(type, "x");
			Expression body = param;

			// A nested field is null when an object above it is: x.A == null ? null : (object)x.A.B
			Expression? parentIsNull = null;
			foreach (var member in key.Split('.')) {
				if (body != param && CanBeNull(body.Type)) {
					var isNull = Expression.Equal(body, Expression.Constant(null, body.Type));
					parentIsNull = parentIsNull is null ? isNull : Expression.OrElse(parentIsNull, isNull);
				}
				body = Expression.PropertyOrField(body, member);
			}
			Expression value = Expression.Convert(body, typeof(object));
			if (parentIsNull is not null) {
				value = Expression.Condition(parentIsNull, Expression.Constant(null, typeof(object)), value);
			}

			return new ExpressionFuncItem<T> {
				ItemExpression = Expression.Lambda<Func<T, object>>(value, param)
			};

		}) as ExpressionFuncItem<T>;

		return exp!.ItemExpression;

	}

	private static bool CanBeNull(Type type) => type.IsValueType is false || Nullable.GetUnderlyingType(type) is not null;

}

internal abstract record ExpressionFuncItem {
}

internal sealed record ExpressionFuncItem<T> : ExpressionFuncItem {
	[AllowNull]
	public Expression<Func<T, object>> ItemExpression { get; init; }
}