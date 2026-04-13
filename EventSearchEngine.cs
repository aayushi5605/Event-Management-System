using System;
using System.Collections.Generic;
using EventMS.DataStructures;
using EventMS.Models;

namespace EventMS.Algorithms
{
    // ALGORITHM: Event Search using Custom Hash Table

    public class EventSearchEngine
    {
        private CustomHashTable<string, EventModel> _nameIndex;
        private CustomHashTable<int, EventModel> _idIndex;

        public EventSearchEngine()
        {
            _nameIndex = new CustomHashTable<string, EventModel>(32);
            _idIndex   = new CustomHashTable<int, EventModel>(32);
        }

        public void LoadEvents(List<EventModel> events)
        {
            foreach (var ev in events)
            {
                _nameIndex.Insert(ev.EventName.ToLower(), ev);
                _idIndex.Insert(ev.EventId, ev);
            }
        }

        public void AddEvent(EventModel ev)
        {
            _nameIndex.Insert(ev.EventName.ToLower(), ev);
            _idIndex.Insert(ev.EventId, ev);
        }

        public void RemoveEvent(EventModel ev)
        {
            _nameIndex.Delete(ev.EventName.ToLower());
            _idIndex.Delete(ev.EventId);
        }

        // Exact match by name — O(1) average
        public EventModel FindByExactName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            return _nameIndex.Search(name.ToLower());
        }

        // Direct lookup by ID — O(1) average
        public EventModel FindById(int eventId)
        {
            return _idIndex.Search(eventId);
        }

        // Partial keyword search — O(n): scans all events
        public List<EventModel> SearchByKeyword(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return _nameIndex.GetAllValues();

            string kw = keyword.ToLower().Trim();
            List<EventModel> results = new List<EventModel>();

            foreach (EventModel ev in _nameIndex.GetAllValues())
            {
                bool matchesName  = ev.EventName.ToLower().Contains(kw);
                bool matchesVenue = ev.Venue.ToLower().Contains(kw);
                bool matchesCat   = ev.Category.ToLower().Contains(kw);
                bool matchesDesc  = ev.Description != null && ev.Description.ToLower().Contains(kw);

                if (matchesName || matchesVenue || matchesCat || matchesDesc)
                    results.Add(ev);
            }

            return results;
        }

        // Category filter — O(n)
        public List<EventModel> FilterByCategory(string category)
        {
            List<EventModel> results = new List<EventModel>();
            foreach (EventModel ev in _nameIndex.GetAllValues())
            {
                if (ev.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                    results.Add(ev);
            }
            return results;
        }

        // Date range filter — O(n)
        public List<EventModel> FilterByDateRange(DateTime from, DateTime to)
        {
            List<EventModel> results = new List<EventModel>();
            foreach (EventModel ev in _nameIndex.GetAllValues())
            {
                if (ev.EventDate >= from && ev.EventDate <= to)
                    results.Add(ev);
            }
            return results;
        }
    }
}
