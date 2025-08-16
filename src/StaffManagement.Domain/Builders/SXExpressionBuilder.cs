using System.Linq.Expressions;
using StaffManagement.Domain.Exceptions;
using StaffManagement.Domain.Interfaces.Requests;
using StaffManagement.Domain.Models;

namespace StaffManagement.Domain.Builders;

public interface ISXExpressionBuilder<TBuilder, TEntity> where TEntity : class
    where TBuilder : ISXExpressionBuilder<TBuilder, TEntity>
{
    SXExpressionModel<TEntity> Build();
    TBuilder SetExpression(Expression<Func<TEntity, bool>> expression);
    TBuilder SetPagination(ISXGetPayload payload);
    TBuilder SetOrder(Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> order);
}

public class SXExpressionBuilder<TEntity> : ISXExpressionBuilder<SXExpressionBuilder<TEntity>, TEntity> where TEntity : class
{
    private readonly SXExpressionModel<TEntity> model;

    public SXExpressionBuilder(Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> order)
    {
        model = new SXExpressionModel<TEntity>
        {
            Order = order
        };
    }

    public SXExpressionBuilder()
    {
        model = new SXExpressionModel<TEntity>();
    }

    public SXExpressionModel<TEntity> Build()
    {
        if (model.UsePaging)
        {
            if (model.PageIndex < 1)
            {
                throw new SXException("Page index must be greater than 0.");
            }

            if (model.PageSize < 1)
            {
                throw new SXException("Page size must be greater than 0.");
            }
        }

        return model;
    }

    public SXExpressionBuilder<TEntity> SetExpression(Expression<Func<TEntity, bool>> expression)
    {
        model.Expression = expression;
        return this;
    }

    public SXExpressionBuilder<TEntity> SetOrder(Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> order)
    {
        model.Order = order;
        return this;
    }

    public SXExpressionBuilder<TEntity> SetPagination(ISXGetPayload payload)
    {
        model.PageIndex = payload.PageIndex;
        model.PageSize = payload.PageSize;
        model.UsePaging = true;
        return this;
    }
}
