using MvcOnlineTicariOtomasyon.Models.Classes;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Helpers
{
    public static class LocationHelper
    {
        public static List<SelectListItem> GetLocationSelectList(Context db, int? selectedId = null)
        {
            var all = db.Locations.ToList();
            var list = new List<SelectListItem>();

            foreach (var loc in all)
            {
                string fullPath = GetLocationPath(loc, all);
                list.Add(new SelectListItem
                {
                    Value = loc.Id.ToString(),
                    Text = fullPath,
                    Selected = (selectedId != null && loc.Id == selectedId)
                });
            }

            return list.OrderBy(x => x.Text).ToList();
        }

        private static string GetLocationPath(Location loc, List<Location> all)
        {
            var parts = new List<string>();
            var current = loc;
            while (current != null)
            {
                parts.Insert(0, current.Name);
                current = all.FirstOrDefault(x => x.Id == current.ParentId);
            }
            return string.Join(" / ", parts);
        }
    }
}
