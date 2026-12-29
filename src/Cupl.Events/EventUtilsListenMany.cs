using System;
using System.Collections.Generic;

namespace Cupl.Events
{
	public static partial class Event
	{
		public static IEvent<Action> ListenMany(this IEnumerable<IEvent<Action>> events) => new AggregatedEvent(events);

		public static IEvent<Action<T>> ListenMany<T>(this IEnumerable<IEvent<Action<T>>> events) => new AggregatedEvent<T>(events);

		public static IEvent<Action<T1, T2>> ListenMany<T1, T2>(this IEnumerable<IEvent<Action<T1, T2>>> events) =>
			new AggregatedEvent<T1, T2>(events);

		public static IEvent<Action<T1, T2, T3>> ListenMany<T1, T2, T3>(this IEnumerable<IEvent<Action<T1, T2, T3>>> events) =>
			new AggregatedEvent<T1, T2, T3>(events);

		public static IEvent<Action<T1, T2, T3, T4>> ListenMany<T1, T2, T3, T4>(this IEnumerable<IEvent<Action<T1, T2, T3, T4>>> events) =>
			new AggregatedEvent<T1, T2, T3, T4>(events);

		public static IEvent<Action<T1, T2, T3, T4, T5>> ListenMany<T1, T2, T3, T4, T5>
		(
			this IEnumerable<IEvent<Action<T1, T2, T3, T4, T5>>> events
		) =>
			new AggregatedEvent<T1, T2, T3, T4, T5>(events);

		public static IEvent<Action<T1, T2, T3, T4, T5, T6>> ListenMany<T1, T2, T3, T4, T5, T6>
		(
			this IEnumerable<IEvent<Action<T1, T2, T3, T4, T5, T6>>> events
		) =>
			new AggregatedEvent<T1, T2, T3, T4, T5, T6>(events);

		public static IEvent<Action<T1, T2, T3, T4, T5, T6, T7>> ListenMany<T1, T2, T3, T4, T5, T6, T7>
		(
			this IEnumerable<IEvent<Action<T1, T2, T3, T4, T5, T6, T7>>> events
		) =>
			new AggregatedEvent<T1, T2, T3, T4, T5, T6, T7>(events);
	}
}
