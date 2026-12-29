using System;
using System.Collections.Generic;

namespace Cupl.Events
{
	public static partial class Event
	{
		public static IEvent<Action<TResult>> MapArgs<TResult>(this IEvent<System.Action> source, Func<TResult> selector) =>
			new MappedEvent<TResult>(source, selector);

		public static IEvent<Action<TResult>> MapArgs<T, TResult>(this IEvent<Action<T>> source, Func<T, TResult> selector) =>
			new MappedEvent<T, TResult>(source, selector);

		public static IEvent<Action<TResult>> MapArgs<T1, T2, TResult>(this IEvent<Action<T1, T2>> source, Func<T1, T2, TResult> selector) =>
			new MappedEvent<T1, T2, TResult>(source, selector);

		public static IEvent<Action<TResult>> MapArgs<T1, T2, T3, TResult>(this IEvent<Action<T1, T2, T3>> source, Func<T1, T2, T3, TResult> selector) =>
			new MappedEvent<T1, T2, T3, TResult>(source, selector);

		public static IEvent<Action<TResult>> MapArgs<T1, T2, T3, T4, TResult>
		(
			this IEvent<Action<T1, T2, T3, T4>> source, Func<T1, T2, T3, T4, TResult> selector
		) =>
			new MappedEvent<T1, T2, T3, T4, TResult>(source, selector);

		public static IEvent<Action<TResult>> MapArgs<T1, T2, T3, T4, T5, TResult>
		(
			this IEvent<Action<T1, T2, T3, T4, T5>> source, Func<T1, T2, T3, T4, T5, TResult> selector
		) =>
			new MappedEvent<T1, T2, T3, T4, T5, TResult>(source, selector);

		public static IEvent<Action<TResult>> MapArgs<T1, T2, T3, T4, T5, T6, TResult>
		(
			this IEvent<Action<T1, T2, T3, T4, T5, T6>> source, Func<T1, T2, T3, T4, T5, T6, TResult> selector
		) =>
			new MappedEvent<T1, T2, T3, T4, T5, T6, TResult>(source, selector);

		public static IEvent<Action<TResult>> MapArgs<T1, T2, T3, T4, T5, T6, T7, TResult>
		(
			this IEvent<Action<T1, T2, T3, T4, T5, T6, T7>> source, Func<T1, T2, T3, T4, T5, T6, T7, TResult> selector
		) =>
			new MappedEvent<T1, T2, T3, T4, T5, T6, T7, TResult>(source, selector);

		public static IEvent<Action<T1, T2>> MapArgsFromTuple<T1, T2>(this IEvent<Action<(T1, T2)>> source) =>
			new DetuplizedEvent<T1, T2>(source);

		public static IEvent<Action<T1, T2, T3>> MapArgsFromTuple<T1, T2, T3>(this IEvent<Action<(T1, T2, T3)>> source) =>
			new DetuplizedEvent<T1, T2, T3>(source);

		public static IEvent<Action<T1, T2, T3, T4>> MapArgsFromTuple<T1, T2, T3, T4>
		(
			this IEvent<Action<(T1, T2, T3, T4)>> source
		) =>
			new DetuplizedEvent<T1, T2, T3, T4>(source);

		public static IEvent<Action<T1, T2, T3, T4, T5>> MapArgsFromTuple<T1, T2, T3, T4, T5>
		(
			this IEvent<Action<(T1, T2, T3, T4, T5)>> source
		) =>
			new DetuplizedEvent<T1, T2, T3, T4, T5>(source);

		public static IEvent<Action<T1, T2, T3, T4, T5, T6>> MapArgsFromTuple<T1, T2, T3, T4, T5, T6>
		(
			this IEvent<Action<(T1, T2, T3, T4, T5, T6)>> source
		) =>
			new DetuplizedEvent<T1, T2, T3, T4, T5, T6>(source);

		public static IEvent<Action<T1, T2, T3, T4, T5, T6, T7>> MapArgsFromTuple<T1, T2, T3, T4, T5, T6, T7>
		(
			this IEvent<Action<(T1, T2, T3, T4, T5, T6, T7)>> source
		) =>
			new DetuplizedEvent<T1, T2, T3, T4, T5, T6, T7>(source);
	}
}
