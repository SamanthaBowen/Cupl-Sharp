#nullable enable

using System;
using System.Collections.Generic;
using System.Collections.Immutable;

namespace Cupl.Events
{
	internal class AggregatedEvent : IEvent<Action>
	{
		private readonly ImmutableArray<IEvent<Action>> publishers;
		private Action? invoked;

		internal AggregatedEvent(IEnumerable<IEvent<Action>> publishers)
		{
			this.publishers = publishers.ToImmutableArray();
		}

		private void OnInvoked() => invoked?.Invoke();

		public void AddHandler(Action handler)
		{
			if (invoked == null)
			{
				foreach (var publisher in publishers)
					publisher.AddHandler(OnInvoked);
			}

			invoked += handler;
		}

		public void RemoveHandler(Action handler)
		{
			invoked -= handler;

			if (invoked == null)
			{
				foreach (var publisher in publishers)
					publisher.RemoveHandler(OnInvoked);
			}
		}
	}

	internal class AggregatedEvent<T> : IEvent<Action<T>>
	{
		private readonly ImmutableArray<IEvent<Action<T>>> publishers;
		private Action<T>? invoked;

		internal AggregatedEvent(IEnumerable<IEvent<Action<T>>> publishers)
		{
			this.publishers = publishers.ToImmutableArray();
		}

		private void OnInvoked(T arg) => invoked?.Invoke(arg);

		public void AddHandler(Action<T> handler)
		{
			if (invoked == null)
			{
				foreach (var publisher in publishers)
					publisher.AddHandler(OnInvoked);
			}

			invoked += handler;
		}

		public void RemoveHandler(Action<T> handler)
		{
			invoked -= handler;

			if (invoked == null)
			{
				foreach (var publisher in publishers)
					publisher.RemoveHandler(OnInvoked);
			}
		}
	}

	internal class AggregatedEvent<T1, T2> : IEvent<Action<T1, T2>>
	{
		private readonly ImmutableArray<IEvent<Action<T1, T2>>> publishers;
		private Action<T1, T2>? invoked;

		internal AggregatedEvent(IEnumerable<IEvent<Action<T1, T2>>> publishers)
		{
			this.publishers = publishers.ToImmutableArray();
		}

		private void OnInvoked(T1 arg1, T2 arg2) => invoked?.Invoke(arg1, arg2);

		public void AddHandler(Action<T1, T2> handler)
		{
			if (invoked == null)
			{
				foreach (var publisher in publishers)
					publisher.AddHandler(OnInvoked);
			}

			invoked += handler;
		}

		public void RemoveHandler(Action<T1, T2> handler)
		{
			invoked -= handler;

			if (invoked == null)
			{
				foreach (var publisher in publishers)
					publisher.RemoveHandler(OnInvoked);
			}
		}
	}

	internal class AggregatedEvent<T1, T2, T3> : IEvent<Action<T1, T2, T3>>
	{
		private readonly ImmutableArray<IEvent<Action<T1, T2, T3>>> publishers;
		private Action<T1, T2, T3>? invoked;

		internal AggregatedEvent(IEnumerable<IEvent<Action<T1, T2, T3>>> publishers)
		{
			this.publishers = publishers.ToImmutableArray();
		}

		private void OnInvoked(T1 arg1, T2 arg2, T3 arg3) => invoked?.Invoke(arg1, arg2, arg3);

		public void AddHandler(Action<T1, T2, T3> handler)
		{
			if (invoked == null)
			{
				foreach (var publisher in publishers)
					publisher.AddHandler(OnInvoked);
			}

			invoked += handler;
		}

		public void RemoveHandler(Action<T1, T2, T3> handler)
		{
			invoked -= handler;

			if (invoked == null)
			{
				foreach (var publisher in publishers)
					publisher.RemoveHandler(OnInvoked);
			}
		}
	}

	internal class AggregatedEvent<T1, T2, T3, T4> : IEvent<Action<T1, T2, T3, T4>>
	{
		private readonly ImmutableArray<IEvent<Action<T1, T2, T3, T4>>> publishers;
		private Action<T1, T2, T3, T4>? invoked;

		internal AggregatedEvent(IEnumerable<IEvent<Action<T1, T2, T3, T4>>> publishers)
		{
			this.publishers = publishers.ToImmutableArray();
		}

		private void OnInvoked(T1 arg1, T2 arg2, T3 arg3, T4 arg4) => invoked?.Invoke(arg1, arg2, arg3, arg4);

		public void AddHandler(Action<T1, T2, T3, T4> handler)
		{
			if (invoked == null)
			{
				foreach (var publisher in publishers)
					publisher.AddHandler(OnInvoked);
			}

			invoked += handler;
		}

		public void RemoveHandler(Action<T1, T2, T3, T4> handler)
		{
			invoked -= handler;

			if (invoked == null)
			{
				foreach (var publisher in publishers)
					publisher.RemoveHandler(OnInvoked);
			}
		}
	}

	internal class AggregatedEvent<T1, T2, T3, T4, T5> : IEvent<Action<T1, T2, T3, T4, T5>>
	{
		private readonly ImmutableArray<IEvent<Action<T1, T2, T3, T4, T5>>> publishers;
		private Action<T1, T2, T3, T4, T5>? invoked;

		internal AggregatedEvent(IEnumerable<IEvent<Action<T1, T2, T3, T4, T5>>> publishers)
		{
			this.publishers = publishers.ToImmutableArray();
		}

		private void OnInvoked(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) =>
			invoked?.Invoke(arg1, arg2, arg3, arg4, arg5);

		public void AddHandler(Action<T1, T2, T3, T4, T5> handler)
		{
			if (invoked == null)
			{
				foreach (var publisher in publishers)
					publisher.AddHandler(OnInvoked);
			}

			invoked += handler;
		}

		public void RemoveHandler(Action<T1, T2, T3, T4, T5> handler)
		{
			invoked -= handler;

			if (invoked == null)
			{
				foreach (var publisher in publishers)
					publisher.RemoveHandler(OnInvoked);
			}
		}
	}

	internal class AggregatedEvent<T1, T2, T3, T4, T5, T6> :
		IEvent<Action<T1, T2, T3, T4, T5, T6>>
	{
		private readonly ImmutableArray<IEvent<Action<T1, T2, T3, T4, T5, T6>>> publishers;
		private Action<T1, T2, T3, T4, T5, T6>? invoked;

		internal AggregatedEvent(IEnumerable<IEvent<Action<T1, T2, T3, T4, T5, T6>>> publishers)
		{
			this.publishers = publishers.ToImmutableArray();
		}

		private void OnInvoked(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6) =>
			invoked?.Invoke(arg1, arg2, arg3, arg4, arg5, arg6);

		public void AddHandler(Action<T1, T2, T3, T4, T5, T6> handler)
		{
			if (invoked == null)
			{
				foreach (var publisher in publishers)
					publisher.AddHandler(OnInvoked);
			}

			invoked += handler;
		}

		public void RemoveHandler(Action<T1, T2, T3, T4, T5, T6> handler)
		{
			invoked -= handler;

			if (invoked == null)
			{
				foreach (var publisher in publishers)
					publisher.RemoveHandler(OnInvoked);
			}
		}
	}

	internal class AggregatedEvent<T1, T2, T3, T4, T5, T6, T7> :
		IEvent<Action<T1, T2, T3, T4, T5, T6, T7>>
	{
		private readonly ImmutableArray<IEvent<Action<T1, T2, T3, T4, T5, T6, T7>>> publishers;
		private Action<T1, T2, T3, T4, T5, T6, T7>? invoked;

		internal AggregatedEvent(IEnumerable<IEvent<Action<T1, T2, T3, T4, T5, T6, T7>>> publishers)
		{
			this.publishers = publishers.ToImmutableArray();
		}

		private void OnInvoked(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7) =>
			invoked?.Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7);

		public void AddHandler(Action<T1, T2, T3, T4, T5, T6, T7> handler)
		{
			if (invoked == null)
			{
				foreach (var publisher in publishers)
					publisher.AddHandler(OnInvoked);
			}

			invoked += handler;
		}

		public void RemoveHandler(Action<T1, T2, T3, T4, T5, T6, T7> handler)
		{
			invoked -= handler;

			if (invoked == null)
			{
				foreach (var publisher in publishers)
					publisher.RemoveHandler(OnInvoked);
			}
		}
	}
}
