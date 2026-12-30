using System;

namespace Cupl.Events
{
	internal class TuplizedEvent<T1, T2> : IEvent<Action<(T1, T2)>>
	{
		private readonly IEvent<Action<T1, T2>> source;
		private Action<(T1, T2)>? invoked;

		internal TuplizedEvent(IEvent<Action<T1, T2>> source)
		{
			this.source = source;
		}

		private void OnInvoked(T1 arg1, T2 arg2) => invoked?.Invoke((arg1, arg2));

		public void AddHandler(Action<(T1, T2)> handler)
		{
			if (invoked == null)
				source.AddHandler(OnInvoked);

			invoked += handler;
		}

		public void RemoveHandler(Action<(T1, T2)> handler)
		{
			invoked -= handler;

			if (invoked == null)
				source.RemoveHandler(OnInvoked);
		}
	}

	internal class TuplizedEvent<T1, T2, T3> : IEvent<Action<(T1, T2, T3)>>
	{
		private readonly IEvent<Action<T1, T2, T3>> source;
		private Action<(T1, T2, T3)>? invoked;

		internal TuplizedEvent(IEvent<Action<T1, T2, T3>> source)
		{
			this.source = source;
		}

		private void OnInvoked(T1 arg1, T2 arg2, T3 arg3) => invoked?.Invoke((arg1, arg2, arg3));

		public void AddHandler(Action<(T1, T2, T3)> handler)
		{
			if (invoked == null)
				source.AddHandler(OnInvoked);

			invoked += handler;
		}

		public void RemoveHandler(Action<(T1, T2, T3)> handler)
		{
			invoked -= handler;

			if (invoked == null)
				source.RemoveHandler(OnInvoked);
		}
	}

	internal class TuplizedEvent<T1, T2, T3, T4> : IEvent<Action<(T1, T2, T3, T4)>>
	{
		private readonly IEvent<Action<T1, T2, T3, T4>> source;
		private Action<(T1, T2, T3, T4)>? invoked;

		internal TuplizedEvent(IEvent<Action<T1, T2, T3, T4>> source)
		{
			this.source = source;
		}

		private void OnInvoked(T1 arg1, T2 arg2, T3 arg3, T4 arg4) =>
			invoked?.Invoke((arg1, arg2, arg3, arg4));

		public void AddHandler(Action<(T1, T2, T3, T4)> handler)
		{
			if (invoked == null)
				source.AddHandler(OnInvoked);

			invoked += handler;
		}

		public void RemoveHandler(Action<(T1, T2, T3, T4)> handler)
		{
			invoked -= handler;

			if (invoked == null)
				source.RemoveHandler(OnInvoked);
		}
	}

	internal class TuplizedEvent<T1, T2, T3, T4, T5> : IEvent<Action<(T1, T2, T3, T4, T5)>>
	{
		private readonly IEvent<Action<T1, T2, T3, T4, T5>> source;
		private Action<(T1, T2, T3, T4, T5)>? invoked;

		internal TuplizedEvent(IEvent<Action<T1, T2, T3, T4, T5>> source)
		{
			this.source = source;
		}

		private void OnInvoked(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) =>
			invoked?.Invoke((arg1, arg2, arg3, arg4, arg5));

		public void AddHandler(Action<(T1, T2, T3, T4, T5)> handler)
		{
			if (invoked == null)
				source.AddHandler(OnInvoked);

			invoked += handler;
		}

		public void RemoveHandler(Action<(T1, T2, T3, T4, T5)> handler)
		{
			invoked -= handler;

			if (invoked == null)
				source.RemoveHandler(OnInvoked);
		}
	}

	internal class TuplizedEvent<T1, T2, T3, T4, T5, T6> : IEvent<Action<(T1, T2, T3, T4, T5, T6)>>
	{
		private readonly IEvent<Action<T1, T2, T3, T4, T5, T6>> source;
		private Action<(T1, T2, T3, T4, T5, T6)>? invoked;

		internal TuplizedEvent(IEvent<Action<T1, T2, T3, T4, T5, T6>> source)
		{
			this.source = source;
		}

		private void OnInvoked(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6) =>
			invoked?.Invoke((arg1, arg2, arg3, arg4, arg5, arg6));

		public void AddHandler(Action<(T1, T2, T3, T4, T5, T6)> handler)
		{
			if (invoked == null)
				source.AddHandler(OnInvoked);

			invoked += handler;
		}

		public void RemoveHandler(Action<(T1, T2, T3, T4, T5, T6)> handler)
		{
			invoked -= handler;

			if (invoked == null)
				source.RemoveHandler(OnInvoked);
		}
	}

	internal class TuplizedEvent<T1, T2, T3, T4, T5, T6, T7> : IEvent<Action<(T1, T2, T3, T4, T5, T6, T7)>>
	{
		private readonly IEvent<Action<T1, T2, T3, T4, T5, T6, T7>> source;
		private Action<(T1, T2, T3, T4, T5, T6, T7)>? invoked;

		internal TuplizedEvent(IEvent<Action<T1, T2, T3, T4, T5, T6, T7>> source)
		{
			this.source = source;
		}

		private void OnInvoked(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7) =>
			invoked?.Invoke((arg1, arg2, arg3, arg4, arg5, arg6, arg7));

		public void AddHandler(Action<(T1, T2, T3, T4, T5, T6, T7)> handler)
		{
			if (invoked == null)
				source.AddHandler(OnInvoked);

			invoked += handler;
		}

		public void RemoveHandler(Action<(T1, T2, T3, T4, T5, T6, T7)> handler)
		{
			invoked -= handler;

			if (invoked == null)
				source.RemoveHandler(OnInvoked);
		}
	}
}
