#nullable enable

using System;

namespace Cupl.Watchables
{
	internal class UnwrappedDefaultableWatchable<T> :
		IWatchable<T?>
	{
		private Action<T?>? valueChanged;
		public event Action<T?>? ValueChanged
		{
			add
			{
				if (valueChanged == null)
				{
					inner = outer.Value;
					if (inner != null)
						inner.ValueChanged += HandleInnerValueChanged;
					outer.ValueChanged += HandleOuterValueChanged;
				}

				valueChanged += value;
			}
			remove
			{
				valueChanged -= value;

				if (valueChanged == null)
				{
					outer.ValueChanged -= HandleOuterValueChanged;
					if (inner != null)
						inner!.ValueChanged -= HandleInnerValueChanged;
					inner = null;
				}
			}
		}

		private readonly IWatchable<IWatchable<T?>?> outer;
		private IWatchable<T?>? inner;

		public T? Value =>
			(inner ?? outer.Value) is IWatchable<T?> valueWatchable ? valueWatchable.Value : default;

		public UnwrappedDefaultableWatchable(IWatchable<IWatchable<T?>?> outer)
		{
			this.outer = outer;
		}

		private void HandleOuterValueChanged(IWatchable<T?>? inner)
		{
			if (this.inner != null)
				this.inner.ValueChanged -= HandleInnerValueChanged;
			this.inner = inner;
			if (this.inner != null)
				this.inner.ValueChanged += HandleInnerValueChanged;
			valueChanged?.Invoke(inner != null ? inner.Value : default);
		}

		private void HandleInnerValueChanged(T? inner)
		{
			valueChanged?.Invoke(inner);
		}
	}
}
