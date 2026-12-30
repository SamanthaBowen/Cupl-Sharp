Cupl.Events is a Cupl library providing event types.

`Cupl.Events.IEvent<TDelegate>` is the interface class for all event objects.

## Event Types

* `Event<TDelegate>`: wrapper for existing AddHandler+RemoveHandler pairs or EventInfos
* `NeverEvent<TDelegate>`: an event that never that never signals
