using AutoMapper;
using EcoleAPI.Application.DTOs;
using EcoleAPI.Domain.Entities;

namespace EcoleAPI.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Etudiant, EtudiantDto>();
        CreateMap<CreateEtudiantRequest, Etudiant>()
            .ForMember(dest => dest.DateInscription, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(_ => true));
        CreateMap<UpdateEtudiantRequest, Etudiant>();

        CreateMap<Professeur, ProfesseurDto>();
        CreateMap<CreateProfesseurRequest, Professeur>()
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(_ => true));
        CreateMap<UpdateProfesseurRequest, Professeur>();

        CreateMap<Cours, CoursDto>()
            .ForMember(dest => dest.ProfesseurNomComplet,
                opt => opt.MapFrom(src => src.Professeur != null
                    ? $"{src.Professeur.Prenom} {src.Professeur.Nom}"
                    : null));
        CreateMap<CreateCoursRequest, Cours>();
        CreateMap<UpdateCoursRequest, Cours>();

        CreateMap<Inscription, InscriptionDto>()
            .ForMember(dest => dest.EtudiantNomComplet,
                opt => opt.MapFrom(src => $"{src.Etudiant.Prenom} {src.Etudiant.Nom}"))
            .ForMember(dest => dest.CoursTitre,
                opt => opt.MapFrom(src => src.Cours.Titre));
        CreateMap<CreateInscriptionRequest, Inscription>()
            .ForMember(dest => dest.DateInscription, opt => opt.MapFrom(_ => DateTime.UtcNow));

        CreateMap<Note, NoteDto>()
            .ForMember(dest => dest.EtudiantNomComplet,
                opt => opt.MapFrom(src => $"{src.Etudiant.Prenom} {src.Etudiant.Nom}"))
            .ForMember(dest => dest.CoursTitre,
                opt => opt.MapFrom(src => src.Cours.Titre));
        CreateMap<CreateNoteRequest, Note>()
            .ForMember(dest => dest.DateAttribution, opt => opt.MapFrom(_ => DateTime.UtcNow));
    }
}
