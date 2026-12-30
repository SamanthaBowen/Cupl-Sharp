using System;

namespace Cupl.Events
{
	public struct NeverEvent<TDelegate> : IEvent<TDelegate>
		where TDelegate : Delegate
	{
		public static NeverEvent<TDelegate> Instance => new NeverEvent<TDelegate>();

		public readonly void AddHandler(TDelegate handler)
		{
		}

		public readonly void RemoveHandler(TDelegate handler)
		{
		}
	}
}
