
using KanbanLite.Boards.Application.DTOs.Board.Requests;
using KanbanLite.Boards.Domain.Enums;
using KanbanLite.Identity.PublicApi.DTOs.Response;
using KanbanLite.Identity.PublicApi.Enums;
using KanbanLite.Organizations.PublicApi.DTOs.Organization.Responses;
using KanbanLite.Organizations.PublicApi.DTOs.OrganizationMember;
using KanbanLite.Organizations.PublicApi.Enums.Organization;
using KanbanLite.Organizations.PublicApi.Enums.OrganizationMember;
using KanbanLite.SharedKernel.Enums;
using System.Data;

namespace KanbanLite.Boards.UnitTests.Fixtures.BoardFixtures;

internal static class BoardFixtureDTOs
{
    internal static class Requests
    {
        public static CreateBoardRequest CreateBoardRequest(
            Guid? orgId,
            string title,
            string description,
            Color coverColor,
            BoardVisibility visibility
            ) => new()
            {

                OrganizationId = orgId,
                Title = title,
                Description = description,
                CoverColor = coverColor,
                Visibility = visibility

            };

    }

    internal static class Responses
    {
        internal static class User
        {
            public static UserPublicResponse PublicResponseApi(
                Guid id,
                string name,
                string email,
                UserPublicRole role,
                StatusPublic status,
                string? avatarUrl,
                DateTime createdAt) =>
                new()
                {
                    Id = id,
                    Name = name,
                    Email = email,
                    Role = role,
                    Status = status,
                    AvatarUrl = avatarUrl ?? string.Empty,
                    CreatedAt = createdAt
                };
        }

        internal static class Organizations
        {
            public static OrganizationPublicResponse PublicResponse(
                Guid id,
                string title,
                string? description,
                string? status,
                OrganizationPublicMemberResponse? owner,
                IEnumerable<OrganizationPublicMemberResponse>? members) =>
                new()
                {
                    Id = id,
                    Title = title,
                    Description = description ?? string.Empty,
                    Status = status ?? string.Empty,
                    Owner = owner,
                    Members = members?.ToList()
                };

            public static OrganizationPublicMemberResponse PublicMemberResponse(
               Guid id,
               Guid organizationId,
               Guid userId,
               OrganizationRolePublic role,
               OrganizationMemberStatusPublic status,
               bool isFavorite = false) =>
               new()
               {
                   Id = id,
                   OrganizationId = organizationId,
                   UserId = userId,
                   Role = role,
                   Status = status,
                   IsFavorite = isFavorite
               };
        }

    }
}