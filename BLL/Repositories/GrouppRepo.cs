using BLL.Interfaces;
using DAL.Data;
using DAL.DomainModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Repositories
{
    public class GrouppRepo:GenaricRepo<Groupp> , IGroupRepo
    {
        public GrouppRepo(AppDbContext db) : base(db)
        {
        }

    }
}
