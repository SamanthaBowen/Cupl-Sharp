using System;

namespace Cupl.Events
{
	public interface IEvent<in TDelegate>
		where TDelegate : Delegate
	{
		public void AddHandler(TDelegate handler);
		public void RemoveHandler(TDelegate handler);
	}
}
