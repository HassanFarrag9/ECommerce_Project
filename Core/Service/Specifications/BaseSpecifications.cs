using DomianLayer.Contracts;
using DomianLayer.Models.ProductModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
    public abstract class BaseSpecifications<TEntity, TKey> : ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public BaseSpecifications(Expression<Func<TEntity, bool>> CriteriaExpression) 
        {
            Criteria= CriteriaExpression;
        }
        public Expression<Func<TEntity, bool>>? Criteria { get; private set; }

        public List<Expression<Func<TEntity, object>>> IncludeExpression { get; } = [];
        #region Sorting
        public Expression<Func<TEntity, object>> OrderBy { get; private set; }
        public Expression<Func<TEntity, object>> OrderByDescending { get; private set; }
        protected void AddOrderBy(Expression<Func<TEntity, object>> OrderByAsc)
        {
            OrderBy=OrderByAsc;
        }
        protected void AddOrderByDesc(Expression<Func<TEntity, object>> OrderByDesc)
        {
            OrderByDescending=OrderByDesc;
        }
        #endregion
        #region Pagination
        public int Take {  get; private set; }
        public int Skip { get; private set; }
        public bool IsPaginated {  get;  set; }
        public void ApplyPagination (int PageSize, int PageIndex)
        {
            IsPaginated=true;
            Take=PageSize;
            Skip=(PageIndex-1)*PageSize;
        }
        #endregion
        protected void AddInclude(Expression<Func<TEntity, object>> includeExpression)
        {
            IncludeExpression.Add(includeExpression);
        }
    }
}
