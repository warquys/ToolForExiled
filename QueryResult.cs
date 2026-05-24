using System;

namespace ToolForExiled
{
	public class QueryResult<TResult>
	{
		public TResult Result
		{
			get
			{
				if (!this._define)
				{
					throw new InvalidOperationException("The result is not define.");
				}
				return this._value;
			}
		}

		public QueryResult(out Action<TResult> set)
		{
			set = delegate(TResult value)
			{
				this._value = value;
				this._define = true;
			};
		}

		public static implicit operator TResult(QueryResult<TResult> qr)
		{
			return qr.Result;
		}

		private TResult _value;

		private bool _define;
	}
}
