using Kapsolah.Core.Model;
using Kapsolah.Core.Specifications;
using Microsoft.EntityFrameworkCore;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kapsolah.Repository
{
    public class SpecificationEvaluator<T> where T : BaseEntity
    {
        // to get medication with brand and category with sorting
        // _dbContext.Medications.where().include(p=>p.brand).iclude(p=>p.category).orderBy().skip().take()
        public static IQueryable<T> GetQuery(IQueryable<T> inputQuery, ISpecifications<T> Spec)
        {
            var query = inputQuery;
            if(Spec.Criteria != null) 
                query = query.Where(Spec.Criteria);

            if(Spec.OrderBy != null)
                query = query.OrderBy(Spec.OrderBy);
            if (Spec.OrderByDesc != null)
                query = query.OrderByDescending(Spec.OrderByDesc);

            if(Spec.IsPaginationEnabled == true)
                query = query.Skip(Spec.Skip).Take(Spec.Take);

            query = Spec.Includes.Aggregate(query, (currentQuery, includeExp) => currentQuery.Include(includeExp));

            return query;
        }
    }
}
