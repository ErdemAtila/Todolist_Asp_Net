using APP.Domain;
using APP.Models;
using CORE.APP.Models;
using CORE.APP.Services;
using Microsoft.EntityFrameworkCore;

namespace APP.Services
{
    public class GroupService : Service<Group>, IService<GroupRequest, GroupResponse>
    {
        public GroupService(DbContext db) : base(db)
        {
        }

        public List<GroupResponse> List()
        {
            return Query().Select(g => new GroupResponse
            {
                Description = g.Description,
                Guid = g.Guid,
                Id = g.Id,
                Name = g.Name
            }).ToList();
        }

        public GroupResponse Item(int id)
        {
            var entity = Query().SingleOrDefault(g => g.Id == id);
            if (entity is null)
                return null;
            return new GroupResponse
            {
                Description = entity.Description,
                Guid = entity.Guid,
                Id = entity.Id,
                Name = entity.Name
            };
        }

        public GroupRequest Edit(int id)
        {
            var entity = Query().SingleOrDefault(g => g.Id == id);
            if (entity is null)
                return null;
            return new GroupRequest
            {
                Description = entity.Description,
                Id = entity.Id,
                Name = entity.Name
            };
        }

        public CommandResponse Create(GroupRequest request)
        {
            if (Query().Any(g => g.Name == request.Name.Trim()))
                return Error("Group with the same name already exists!");
            var entity = new Group
            {
                Description = request.Description?.Trim(),
                Name = request.Name?.Trim()
            };
            Create(entity);
            return Success("Group created successfully.", entity.Id);
        }

        public CommandResponse Update(GroupRequest request)
        {
            if (Query().Any(g => g.Id != request.Id && g.Name == request.Name.Trim()))
                return Error("Group with the same name already exists!");
            var entity = Query().SingleOrDefault(g => g.Id == request.Id);
            if (entity is null)
                return Error("Group not found!");
            entity.Description = request.Description?.Trim();
            entity.Name = request.Name?.Trim();
            Update(entity);
            return Success("Group updated successfully.", entity.Id);
        }

        public CommandResponse Delete(int id)
        {
            var entity = Query().SingleOrDefault(g => g.Id == id);
            if (entity is null)
                return Error("Group not found!");
            Delete(entity);
            return Success("Group deleted successfully.", entity.Id);
        }
    }
}
