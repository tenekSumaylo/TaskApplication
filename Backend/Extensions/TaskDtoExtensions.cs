using TaskApp.Dtos;
using TaskApp.Models;

namespace TaskApp.Extensions
{
    public static class TaskDtoExtensions
    {
        public static void DtotoEntity(this TaskRequest dto, TaskModel task)
        {
            if ( dto is null || task is null )
            {
                throw new Exception("Null references are present...");
            }

            task.DueDate = dto.DueDate;
            task.IsDone = dto.IsDone;
            task.EstimateHours = dto.EstimatedHours;
            task.Category = dto.Category;
            task.Title = dto.Title;
        }

        public static TaskModel DtoToEntityObject(this TaskRequest dto) => new TaskModel
        {
            Title = dto.Title,
            DueDate = dto.DueDate,
            IsDone = dto.IsDone,
            Category = dto.Category,
            EstimateHours = dto.EstimatedHours
        };

        public static TaskResponse EntityToDtoMapper( this TaskModel task ) => new TaskResponse(task.Id, task.Title, task.DueDate, task.Category, task.EstimateHours, task.IsDone);

        public static IEnumerable<TaskResponse> EntityToDtoCollectionMapper(this IEnumerable<TaskModel> tasks) { 
            if (tasks is null || !tasks.Any() )
            {
                return Enumerable.Empty<TaskResponse>();
            }
            return tasks.Select(i => new TaskResponse(i.Id, i.Title, i.DueDate, i.Category, i.EstimateHours, i.IsDone)).ToList(); 
        }
   }
}
