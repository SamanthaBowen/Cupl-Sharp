using System;

namespace Cupl.Events
{
	internal class MappedEvent<U> : IEvent<Action<U>>
	{
		private readonly IEvent<Action> source;
		private readonly Func<U> function;
		private Action<U>? invoked;

		internal MappedEvent(IEvent<Action> source, Func<U> function)
		{
			this.source = source;
			this.function = function;
		}

		private void OnInvoked() => invoked?.Invoke(function());

		public void AddHandler(Action<U> handler)
		{
			if (invoked == null)
				source.AddHandler(OnInvoked);

			invoked += handler;
		}

		public void RemoveHandler(Action<U> handler)
		{
			invoked -= handler;

			if (invoked == null)
				source.RemoveHandler(OnInvoked);
		}
	}

	internal class MappedEvent<T, U> : IEvent<Action<U>>
	{
		private readonly IEvent<Action<T>> source;
		private readonly Func<T, U> function;
		private Action<U>? invoked;

		internal MappedEvent(IEvent<Action<T>> source, Func<T, U> function)
		{
			this.source = source;
			this.function = function;
		}

		private void OnInvoked(T arg) => invoked?.Invoke(function(arg));

		public void AddHandler(Action<U> handler)
		{
			if (invoked == null)
				source.AddHandler(OnInvoked);

			invoked += handler;
		}

		public void RemoveHandler(Action<U> handler)
		{
			invoked -= handler;

			if (invoked == null)
				source.RemoveHandler(OnInvoked);
		}
	}

	internal class MappedEvent<T1, T2, U> : IEvent<Action<U>>
	{
		private readonly IEvent<Action<T1, T2>> source;
		private readonly Func<T1, T2, U> function;
		private Action<U>? invoked;

		internal MappedEvent(IEvent<Action<T1, T2>> source, Func<T1, T2, U> function)
		{
			this.source = source;
			this.function = function;
		}

		private void OnInvoked(T1 arg1, T2 arg2) => invoked?.Invoke(function(arg1, arg2));

		public void AddHandler(Action<U> handler)
		{
			if (invoked == null)
				source.AddHandler(OnInvoked);

			invoked += handler;
		}

		public void RemoveHandler(Action<U> handler)
		{
			invoked -= handler;

			if (invoked == null)
				source.RemoveHandler(OnInvoked);
		}
	}

	internal class MappedEvent<T1, T2, T3, U> : IEvent<Action<U>>
	{
		private readonly IEvent<Action<T1, T2, T3>> source;
		private readonly Func<T1, T2, T3, U> function;
		private Action<U>? invoked;

		internal MappedEvent(IEvent<Action<T1, T2, T3>> source, Func<T1, T2, T3, U> function)
		{
			this.source = source;
			this.function = function;
		}

		private void OnInvoked(T1 arg1, T2 arg2, T3 arg3) => invoked?.Invoke(function(arg1, arg2, arg3));

		public void AddHandler(Action<U> handler)
		{
			if (invoked == null)
				source.AddHandler(OnInvoked);

			invoked += handler;
		}

		public void RemoveHandler(Action<U> handler)
		{
			invoked -= handler;

			if (invoked == null)
				source.RemoveHandler(OnInvoked);
		}
	}

	internal class MappedEvent<T1, T2, T3, T4, U> : IEvent<Action<U>>
	{
		private readonly IEvent<Action<T1, T2, T3, T4>> source;
		private readonly Func<T1, T2, T3, T4, U> function;
		private Action<U>? invoked;

		internal MappedEvent(IEvent<Action<T1, T2, T3, T4>> source, Func<T1, T2, T3, T4, U> function)
		{
			this.source = source;
			this.function = function;
		}

		private void OnInvoked(T1 arg1, T2 arg2, T3 arg3, T4 arg4) =>
			invoked?.Invoke(function(arg1, arg2, arg3, arg4));

		public void AddHandler(Action<U> handler)
		{
			if (invoked == null)
				source.AddHandler(OnInvoked);

			invoked += handler;
		}

		public void RemoveHandler(Action<U> handler)
		{
			invoked -= handler;

			if (invoked == null)
				source.RemoveHandler(OnInvoked);
		}
	}

	internal class MappedEvent<T1, T2, T3, T4, T5, U> : IEvent<Action<U>>
	{
		private readonly IEvent<Action<T1, T2, T3, T4, T5>> source;
		private readonly Func<T1, T2, T3, T4, T5, U> function;
		private Action<U>? invoked;

		internal MappedEvent(IEvent<Action<T1, T2, T3, T4, T5>> source, Func<T1, T2, T3, T4, T5, U> function)
		{
			this.source = source;
			this.function = function;
		}

		private void OnInvoked(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) =>
			invoked?.Invoke(function(arg1, arg2, arg3, arg4, arg5));

		public void AddHandler(Action<U> handler)
		{
			if (invoked == null)
				source.AddHandler(OnInvoked);

			invoked += handler;
		}

		public void RemoveHandler(Action<U> handler)
		{
			invoked -= handler;

			if (invoked == null)
				source.RemoveHandler(OnInvoked);
		}
	}

	internal class MappedEvent<T1, T2, T3, T4, T5, T6, U> : IEvent<Action<U>>
	{
		private readonly IEvent<Action<T1, T2, T3, T4, T5, T6>> source;
		private readonly Func<T1, T2, T3, T4, T5, T6, U> function;
		private Action<U>? invoked;

		internal MappedEvent
		(
			IEvent<Action<T1, T2, T3, T4, T5, T6>> source,
			Func<T1, T2, T3, T4, T5, T6, U> function
		)
		{
			this.source = source;
			this.function = function;
		}

		private void OnInvoked(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6) =>
			invoked?.Invoke(function(arg1, arg2, arg3, arg4, arg5, arg6));

		public void AddHandler(Action<U> handler)
		{
			if (invoked == null)
				source.AddHandler(OnInvoked);

			invoked += handler;
		}

		public void RemoveHandler(Action<U> handler)
		{
			invoked -= handler;

			if (invoked == null)
				source.RemoveHandler(OnInvoked);
		}
	}

	internal class MappedEvent<T1, T2, T3, T4, T5, T6, T7, U> : IEvent<Action<U>>
	{
		private readonly IEvent<Action<T1, T2, T3, T4, T5, T6, T7>> source;
		private readonly Func<T1, T2, T3, T4, T5, T6, T7, U> function;
		private Action<U>? invoked;

		internal MappedEvent
		(
			IEvent<Action<T1, T2, T3, T4, T5, T6, T7>> source,
			Func<T1, T2, T3, T4, T5, T6, T7, U> function
		)
		{
			this.source = source;
			this.function = function;
		}

		private void OnInvoked(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7) =>
			invoked?.Invoke(function(arg1, arg2, arg3, arg4, arg5, arg6, arg7));

		public void AddHandler(Action<U> handler)
		{
			if (invoked == null)
				source.AddHandler(OnInvoked);

			invoked += handler;
		}

		public void RemoveHandler(Action<U> handler)
		{
			invoked -= handler;

			if (invoked == null)
				source.RemoveHandler(OnInvoked);
		}
	}
}
