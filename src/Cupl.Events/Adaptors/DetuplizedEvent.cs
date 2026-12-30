using System;

namespace Cupl.Events
{
	internal class DetuplizedEvent<T1, T2> : IEvent<Action<T1, T2>>
	{
		private readonly IEvent<Action<(T1, T2)>> source;
		private Action<T1, T2>? invoked;

		internal DetuplizedEvent(IEvent<Action<(T1, T2)>> source)
		{
			this.source = source;
		}

		private void OnInvoked((T1, T2) tuple) => invoked?.Invoke(tuple.Item1, tuple.Item2);

		public void AddHandler(Action<T1, T2> handler)
		{
			if (invoked == null)
				source.AddHandler(OnInvoked);

			invoked += handler;
		}

		public void RemoveHandler(Action<T1, T2> handler)
		{
			invoked -= handler;

			if (invoked == null)
				source.RemoveHandler(OnInvoked);
		}
	}

	internal class DetuplizedEvent<T1, T2, T3> : IEvent<Action<T1, T2, T3>>
	{
		private readonly IEvent<Action<(T1, T2, T3)>> source;
		private Action<T1, T2, T3>? invoked;

		internal DetuplizedEvent(IEvent<Action<(T1, T2, T3)>> source)
		{
			this.source = source;
		}

		private void OnInvoked((T1, T2, T3) tuple) => invoked?.Invoke(tuple.Item1, tuple.Item2, tuple.Item3);

		public void AddHandler(Action<T1, T2, T3> handler)
		{
			if (invoked == null)
				source.AddHandler(OnInvoked);

			invoked += handler;
		}

		public void RemoveHandler(Action<T1, T2, T3> handler)
		{
			invoked -= handler;

			if (invoked == null)
				source.RemoveHandler(OnInvoked);
		}
	}

	internal class DetuplizedEvent<T1, T2, T3, T4> : IEvent<Action<T1, T2, T3, T4>>
	{
		private readonly IEvent<Action<(T1, T2, T3, T4)>> source;
		private Action<T1, T2, T3, T4>? invoked;

		internal DetuplizedEvent(IEvent<Action<(T1, T2, T3, T4)>> source)
		{
			this.source = source;
		}

		private void OnInvoked((T1, T2, T3, T4) tuple) =>
			invoked?.Invoke(tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item4);

		public void AddHandler(Action<T1, T2, T3, T4> handler)
		{
			if (invoked == null)
				source.AddHandler(OnInvoked);

			invoked += handler;
		}

		public void RemoveHandler(Action<T1, T2, T3, T4> handler)
		{
			invoked -= handler;

			if (invoked == null)
				source.RemoveHandler(OnInvoked);
		}
	}

	internal class DetuplizedEvent<T1, T2, T3, T4, T5> : IEvent<Action<T1, T2, T3, T4, T5>>
	{
		private readonly IEvent<Action<(T1, T2, T3, T4, T5)>> source;
		private Action<T1, T2, T3, T4, T5>? invoked;

		internal DetuplizedEvent(IEvent<Action<(T1, T2, T3, T4, T5)>> source)
		{
			this.source = source;
		}

		private void OnInvoked((T1, T2, T3, T4, T5) tuple) =>
			invoked?.Invoke(tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item4, tuple.Item5);

		public void AddHandler(Action<T1, T2, T3, T4, T5> handler)
		{
			if (invoked == null)
				source.AddHandler(OnInvoked);

			invoked += handler;
		}

		public void RemoveHandler(Action<T1, T2, T3, T4, T5> handler)
		{
			invoked -= handler;

			if (invoked == null)
				source.RemoveHandler(OnInvoked);
		}
	}

	internal class DetuplizedEvent<T1, T2, T3, T4, T5, T6> :
		IEvent<Action<T1, T2, T3, T4, T5, T6>>
	{
		private readonly IEvent<Action<(T1, T2, T3, T4, T5, T6)>> source;
		private Action<T1, T2, T3, T4, T5, T6>? invoked;

		internal DetuplizedEvent(IEvent<Action<(T1, T2, T3, T4, T5, T6)>> source)
		{
			this.source = source;
		}

		private void OnInvoked((T1, T2, T3, T4, T5, T6) tuple) =>
			invoked?.Invoke(tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item4, tuple.Item5, tuple.Item6);

		public void AddHandler(Action<T1, T2, T3, T4, T5, T6> handler)
		{
			if (invoked == null)
				source.AddHandler(OnInvoked);

			invoked += handler;
		}

		public void RemoveHandler(Action<T1, T2, T3, T4, T5, T6> handler)
		{
			invoked -= handler;

			if (invoked == null)
				source.RemoveHandler(OnInvoked);
		}
	}

	internal class DetuplizedEvent<T1, T2, T3, T4, T5, T6, T7> :
		IEvent<Action<T1, T2, T3, T4, T5, T6, T7>>
	{
		private readonly IEvent<Action<(T1, T2, T3, T4, T5, T6, T7)>> source;
		private Action<T1, T2, T3, T4, T5, T6, T7>? invoked;

		internal DetuplizedEvent(IEvent<Action<(T1, T2, T3, T4, T5, T6, T7)>> source)
		{
			this.source = source;
		}

		private void OnInvoked((T1, T2, T3, T4, T5, T6, T7) tuple) =>
			invoked?.Invoke(tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item4, tuple.Item5, tuple.Item6, tuple.Item7);

		public void AddHandler(Action<T1, T2, T3, T4, T5, T6, T7> handler)
		{
			if (invoked == null)
				source.AddHandler(OnInvoked);

			invoked += handler;
		}

		public void RemoveHandler(Action<T1, T2, T3, T4, T5, T6, T7> handler)
		{
			invoked -= handler;

			if (invoked == null)
				source.RemoveHandler(OnInvoked);
		}
	}
}
