using System;
using System.Reflection;

namespace Cupl.Events
{
	public struct Event<T> : IEvent<T>
		where T : Delegate
	{
		private Action<T> addHandler;
		private Action<T> removeHandler;

		public Event(Action<T> addHandler, Action<T> removeHandler)
		{
			this.addHandler = addHandler;
			this.removeHandler = removeHandler;
		}

		public Event(EventInfo eventInfo)
		{
			if (!((eventInfo.AddMethod?.IsStatic ?? false) && (eventInfo.RemoveMethod?.IsStatic ?? false)))
				throw new ArgumentException("Event without target must have static Add and Remove methods.");

			#if (NETSTANDARD && !NETSTANDARD2_1) || (NET && NET5_0_OR_GREATER) || (!NETSTANDARD && !NET)
			addHandler = eventInfo.AddMethod.CreateDelegate<Action<T>>();
			removeHandler = eventInfo.RemoveMethod.CreateDelegate<Action<T>>();
			#else
			addHandler = (Action<T>)eventInfo.AddMethod.CreateDelegate(typeof(Action<T>));
			removeHandler = (Action<T>)eventInfo.RemoveMethod.CreateDelegate(typeof(Action<T>));
			#endif
		}

		public Event(EventInfo eventInfo, object target)
		{
			if (!((eventInfo.AddMethod != null) && (eventInfo.RemoveMethod != null)))
				throw new ArgumentException("Event must have Add and Remove methods.");

			#if (NETSTANDARD && !NETSTANDARD2_1) || (NET && NET5_0_OR_GREATER) || (!NETSTANDARD && !NET)
			addHandler = eventInfo.AddMethod.CreateDelegate<Action<T>>(target);
			removeHandler = eventInfo.RemoveMethod.CreateDelegate<Action<T>>(target);
			#else
			addHandler = (Action<T>)eventInfo.AddMethod.CreateDelegate(typeof(Action<T>), target);
			removeHandler = (Action<T>)eventInfo.RemoveMethod.CreateDelegate(typeof(Action<T>), target);
			#endif
		}

		public readonly void Add(T handler)
		{
			addHandler(handler);
		}

		public readonly void Remove(T handler)
		{
			removeHandler(handler);
		}
	}
}
