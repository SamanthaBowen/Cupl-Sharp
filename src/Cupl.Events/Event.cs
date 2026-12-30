using System;
using System.Reflection;

namespace Cupl.Events
{
	public struct Event<TDelegate> : IEvent<TDelegate>
		where TDelegate : Delegate
	{
		private readonly Action<TDelegate> addHandler;
		private readonly Action<TDelegate> removeHandler;

		public Event(Action<TDelegate> addHandler, Action<TDelegate> removeHandler)
		{
			this.addHandler = addHandler;
			this.removeHandler = removeHandler;
		}

		public Event(EventInfo eventInfo)
		{
			if (!((eventInfo.AddMethod?.IsStatic ?? false) && (eventInfo.RemoveMethod?.IsStatic ?? false)))
				throw new ArgumentException("Event without target must have static Add and Remove methods.");

			#if (NETSTANDARD && !NETSTANDARD2_1) || (NET && NET5_0_OR_GREATER) || (!NETSTANDARD && !NET)
			addHandler = eventInfo.AddMethod.CreateDelegate<Action<TDelegate>>();
			removeHandler = eventInfo.RemoveMethod.CreateDelegate<Action<TDelegate>>();
			#else
			addHandler = (Action<TDelegate>)eventInfo.AddMethod.CreateDelegate(typeof(Action<TDelegate>));
			removeHandler = (Action<TDelegate>)eventInfo.RemoveMethod.CreateDelegate(typeof(Action<TDelegate>));
			#endif
		}

		public Event(EventInfo eventInfo, object target)
		{
			if (!((eventInfo.AddMethod != null) && (eventInfo.RemoveMethod != null)))
				throw new ArgumentException("Event must have Add and Remove methods.");

			#if (NETSTANDARD && !NETSTANDARD2_1) || (NET && NET5_0_OR_GREATER) || (!NETSTANDARD && !NET)
			addHandler = eventInfo.AddMethod.CreateDelegate<Action<TDelegate>>(target);
			removeHandler = eventInfo.RemoveMethod.CreateDelegate<Action<TDelegate>>(target);
			#else
			addHandler = (Action<TDelegate>)eventInfo.AddMethod.CreateDelegate(typeof(Action<TDelegate>), target);
			removeHandler = (Action<TDelegate>)eventInfo.RemoveMethod.CreateDelegate(typeof(Action<TDelegate>), target);
			#endif
		}

		public readonly void AddHandler(TDelegate handler)
		{
			addHandler(handler);
		}

		public readonly void RemoveHandler(TDelegate handler)
		{
			removeHandler(handler);
		}
	}
}
