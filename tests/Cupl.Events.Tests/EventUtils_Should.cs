using Cupl.Events;

namespace Cupl.Events.Tests;

public class EventUtils_Should
{
	private class Mutable<T>
	{
		public T Value { get; set; }

		public Mutable(T value)
		{
			Value = value;
		}
	}

	private class EventSource<T> :
		IEvent<Action<T>>
	{
		private Action<T>? invoked;

		public void AddHandler(Action<T> handler) => invoked += handler;
		public void RemoveHandler(Action<T> handler) => invoked -= handler;

		public void Invoke(T arg) => invoked?.Invoke(arg);
	}

	private class EventSource<T1, T2, T3> :
		IEvent<Action<T1, T2, T3>>
	{
		private Action<T1, T2, T3>? invoked;

		public void AddHandler(Action<T1, T2, T3> handler) => invoked += handler;
		public void RemoveHandler(Action<T1, T2, T3> handler) => invoked -= handler;

		public void Invoke(T1 arg1, T2 arg2, T3 arg3) =>
			invoked?.Invoke(arg1, arg2, arg3);
	}

	private class EventSource<T1, T2, T3, T4> :
		IEvent<Action<T1, T2, T3, T4>>
	{
		private Action<T1, T2, T3, T4>? invoked;

		public void AddHandler(Action<T1, T2, T3, T4> handler) => invoked += handler;
		public void RemoveHandler(Action<T1, T2, T3, T4> handler) => invoked -= handler;

		public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4) =>
			invoked?.Invoke(arg1, arg2, arg3, arg4);
	}

	[Test]
	public void TestListenMany()
	{
		var ranArgs = new Mutable<(bool, int, string, object?)?>(null);
		var event1 = new EventSource<bool, int, string, object?>();
		var event2 = new EventSource<bool, int, string, object?>();
		var event3 = new EventSource<bool, int, string, object?>();
		var event4 = new EventSource<bool, int, string, object?>();
		IEnumerable<EventSource<bool, int, string, object?>> events = [event1, event2, event3, event4];
		var listenManyEvent = events.ListenMany();

		Action<bool, int, string, object?> handler =
			(b, i, s, o) =>
			{
				ranArgs.Value = (b, i, s, o);
			};

		listenManyEvent.AddHandler(handler);

		event1.Invoke(true, 1, "hello", event1);
		Assert.That(ranArgs.Value, Is.EqualTo((true, 1, "hello", event1)));
		ranArgs.Value = null;

		event4.Invoke(false, 42, "world", null);
		Assert.That(ranArgs.Value, Is.EqualTo((false, 42, "world", (object?)null)));
		ranArgs.Value = null;

		listenManyEvent.RemoveHandler(handler);

		event4.Invoke(false, 42, "world", null);
		Assert.That(ranArgs.Value, Is.EqualTo(null));
	}

	[Test]
	public void TestMapArgs()
	{
		var eventSource = new EventSource<int, int, int>();
		var addedEvent = eventSource.MapArgs((a, b, c) => a + b + c);

		var ranArgs = new Mutable<int>(0);
		Action<int> handler = x => ranArgs.Value = x;
		addedEvent.AddHandler(handler);

		eventSource.Invoke(1, 2, 3);
		Assert.That(ranArgs.Value, Is.EqualTo(6));
		ranArgs.Value = 0;

		eventSource.Invoke(0, 1, 41);
		Assert.That(ranArgs.Value, Is.EqualTo(42));
		ranArgs.Value = 0;

		addedEvent.RemoveHandler(handler);
		eventSource.Invoke(1, 2, 3);
		Assert.That(ranArgs.Value, Is.EqualTo(0));
	}

	[Test]
	public void TestMapArgsFromTuple()
	{
		var eventSource = new EventSource<(int, int, int)>();
		var mappedFromTupleEvent = eventSource.MapArgsFromTuple();

		var ranArgs = new Mutable<int>(0);
		Action<int, int, int> handler = (a, b, c) => ranArgs.Value = a + b + c;
		mappedFromTupleEvent.AddHandler(handler);

		eventSource.Invoke((1, 2, 3));
		Assert.That(ranArgs.Value, Is.EqualTo(6));
		ranArgs.Value = 0;

		eventSource.Invoke((0, 1, 41));
		Assert.That(ranArgs.Value, Is.EqualTo(42));
		ranArgs.Value = 0;

		mappedFromTupleEvent.RemoveHandler(handler);
		eventSource.Invoke((1, 2, 3));
		Assert.That(ranArgs.Value, Is.EqualTo(0));
	}
}
