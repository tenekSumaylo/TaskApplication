using System.Threading.Tasks;
using TaskApp.Migrations;
using TaskApp.Models;

namespace TaskApp.Extensions
{
    public static class myExtension
    {
        public static IEnumerable<TaskModel> SortModel( this List<TaskModel> model )
        {
            if ( model is null || model.Count == 0)
            {
                return Enumerable.Empty<TaskModel>();
            }

            if (model.FirstOrDefault() is not null )
            {
                return Enumerable.Concat(
                    model.Where(i => i.IsDone is false)
                    .Where(i => i.DueDate != null).OrderBy(d => d.DueDate).Select(i => i).ToList(), 
                    model.Where(i => i.IsDone is false).Where(i => i.DueDate is null).Select(b => b).ToList())
                    .Concat(model.Where(i => i.IsDone).Select(g => g).ToList());
                /*
                var fNot = model.Where(i => i.IsDone is false).Where(i => i.DueDate != null).OrderBy(d => d.DueDate).Select( i => i).ToList();
                fNot.AddRange(model.Where(i => i.IsDone is false).Where(i => i.DueDate is null).Select(b => b).ToList());
                fNot.AddRange(model.Where(i => i.IsDone).Select(g => g).ToList());
                return fNot; */
                /*
                var finished = new List<TaskModel>();
                var unfinished = new List<TaskModel>();
                foreach (var task in model)
                {
                    if (task.IsDone)
                    {
                        finished.Add(task);
                    }
                    else
                    {
                        unfinished.Add(task);
                    }
                }
                var sortedDue = unfinished.Where(i => i.DueDate != null).Select(i => i).OrderBy(order => order.DueDate).ToList();
                sortedDue.AddRange(unfinished.Where(i => i.DueDate is null).Select(t => t).ToList());
                var sortedFinished = finished.OrderBy(i => i.DueDate).OrderByDescending(i => i.DueDate).ToList();
                sortedDue.AddRange(sortedFinished);
                return sortedDue;*/
            }
            throw new Exception("Model is null");
        }
    }
}
