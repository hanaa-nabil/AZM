using AZM.Application.DTOs.User;
using AZM.Application.Users.Queries;
using AZM.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AZM.Application.Users.Handlers
{
    public class GetMyProfileHandler : IRequestHandler<GetMyProfileQuery, UserProfileDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IFollowRepository _followRepository;

        public GetMyProfileHandler(IUserRepository userRepository, IFollowRepository followRepository)
        {
            _userRepository = userRepository;
            _followRepository = followRepository;
        }

        public async Task<UserProfileDto> Handle(GetMyProfileQuery request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdWithDetailsAsync(request.UserId)
                ?? throw new KeyNotFoundException("User not found.");

            var followersCount = await _followRepository.GetFollowersCountAsync(user.Id);
            var followingCount = await _followRepository.GetFollowingCountAsync(user.Id);

            return new UserProfileDto
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Username = user.UserName ?? string.Empty,
                Bio = user.Profile?.Bio,
                ProfilePhotoUrl = user.ProfilePhotoUrl,
                IsIdVerified = user.IsIdVerified,
                Sports = user.Sports.Select(s => s.Sport).ToList(),
                EventsJoinedCount = user.Profile?.EventsJoinedCount ?? 0,
                EventsCompletedCount = user.Profile?.EventsCompletedCount ?? 0,
                TotalDistanceMeters = user.Profile?.TotalDistanceMeters ?? 0,
                TotalStepCount = user.Profile?.TotalStepCount ?? 0,
                Location = user.Profile?.Location,
                BirthDate = user.BirthDate,
                Gender = user.Gender,
                CreatedAtUtc = user.CreatedAtUtc,
                FcmToken = user.FcmToken,
                FollowersCount = followersCount,
                FollowingCount = followingCount,
                ShareLocation= user.Profile?.ShareLocation ?? false,
            };
        }
    }
}
