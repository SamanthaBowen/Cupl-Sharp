using System;

namespace Cupl.Events
{
	public struct NeverEvent<T> : IEvent<T>
		where T : Delegate
	{
		public void Add(T handler)
		{
		}

		public void Remove(T handler)
		{
		}
	}
}
