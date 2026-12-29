using System;

namespace Cupl.Events
{
	public interface IEvent<in T>
		where T : Delegate
	{
		public void Add(T handler);
		public void Remove(T handler);
	}
}
