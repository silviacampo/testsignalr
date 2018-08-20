using AgendaSignalR.Domain.Entities;
using AgendaSignalR.Infrastructure.Abstract;
using System.Linq;

namespace AgendaSignalR.Infrastructure.Concrete
{
    public class CommentRepository : ICommentRepository
    {
        private AgendaContext context;

        public CommentRepository(AgendaContext cont)
        {
            context = cont;
        }
        public IQueryable<comment> Comments
        {
            get
            {
                return context.comment;
            }
        }
    }
}
