using AutoMapper;
using CenterProject.ViewModel;
using DAL.DomainModel;

namespace CenterProject.Helpers
{
    public class MappingProfile : Profile
    {

        public MappingProfile()
        {
            CreateMap<Student, StudentViewModel>().ReverseMap();
        }
    }
}
