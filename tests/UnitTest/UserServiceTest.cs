using Moq;
using Repositories.Interfaces;
using Entities;
using Shared;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Identity;
using UnitOfWork;
using RegieMaster.Services;

namespace UnitTest
{
    public class UserServiceTest
    {
        private readonly Mock<IUserRepository> _mockRepository;
        private readonly Mock<IRegieMasterUnitOfWork> _mockUow;
        private readonly UserService _service;
        private readonly Mock<AutoMapper.IMapper> _mockMapper;
        private readonly Mock<UserManager<UserEntity>> _mockUserManager;

        public UserServiceTest()
        {
            _mockRepository = new Mock<IUserRepository>();
            _mockUow = new Mock<IRegieMasterUnitOfWork>();
            
            var userStoreMock = new Mock<IUserStore<UserEntity>>();
            _mockUserManager = new Mock<UserManager<UserEntity>>(
                userStoreMock.Object, null, null, null, null, null, null, null, null);

            _mockUow.Setup(uow => uow.Users).Returns(_mockRepository.Object);
            _mockMapper = new Mock<AutoMapper.IMapper>();
            // Generic mapper setups to return simple models/dtos for tests
            _mockMapper.Setup(m => m.Map<IEnumerable<Model.UserModel>>(It.IsAny<IEnumerable<UserEntity>>()))
                .Returns((IEnumerable<UserEntity> ents) => ents.Select(e => new Model.UserModel(e.Id, e.Email ?? "email", e.UserName ?? "user", e.PasswordHash ?? "pw", e.IsAdmin, e.UrlServer)).ToList());

            _mockMapper.Setup(m => m.Map<IEnumerable<DTO.UserDto>>(It.IsAny<IEnumerable<Model.UserModel>>()))
                .Returns((IEnumerable<Model.UserModel> mods) => mods.Select(m => new DTO.UserDto { Id = m.Id, Email = m.Email, UserName = m.Username, IsAdmin = m.IsAdmin }).ToList());

            _mockMapper.Setup(m => m.Map<Model.UserModel>(It.IsAny<UserEntity>()))
                .Returns((UserEntity e) => new Model.UserModel(e.Id, e.Email ?? "email", e.UserName ?? "user", e.PasswordHash ?? "pw", e.IsAdmin, e.UrlServer));

            _mockMapper.Setup(m => m.Map<DTO.UserDto>(It.IsAny<UserEntity>()))
                .Returns((UserEntity e) => new DTO.UserDto { Id = e.Id, Email = e.Email, UserName = e.UserName, IsAdmin = e.IsAdmin });

            _mockMapper.Setup(m => m.Map<DTO.UserDto>(It.IsAny<Model.UserModel>()))
                .Returns((Model.UserModel m) => new DTO.UserDto { Id = m.Id, Email = m.Email, UserName = m.Username, IsAdmin = m.IsAdmin });

            _service = new UserService(_mockUow.Object, _mockUserManager.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsPagingResult_WhenUsersExist()
        {
            var users = new List<UserEntity>
            {
                new UserEntity { Id = 1, Email = "test1@test.com", UserName = "User1" },
                new UserEntity { Id = 2, Email = "test2@test.com", UserName = "User2" }
            };
            var pagingResult = new PagingResult<UserEntity>
            {
                Items = users,
                TotalCount = 2,
                PageIndex = 0,
                CountPerPage = 10
            };

            _mockRepository.Setup(repo => repo.GetAll(null!, 0, 10))
                .ReturnsAsync(pagingResult);


            var result = await _service.GetAll(0, 0, 10);


            Assert.NotNull(result);
            Assert.Equal(2, result.TotalCount);
            Assert.Equal(2, result.Items.Count());
            Assert.Equal("test1@test.com", result.Items.First().Email);
        }

        [Fact]
        public async Task GetById_ReturnsUserDto_WhenUserExists()
        {

            var user = new UserEntity { Id = 1, Email = "test@test.com", UserName = "TestUser" };
            _mockRepository.Setup(repo => repo.GetById(1))
                .ReturnsAsync(user);


            var result = await _service.GetById(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("test@test.com", result.Email);
        }

        [Fact]
        public async Task GetById_ReturnsNull_WhenUserDoesNotExist()
        {
            _mockRepository.Setup(repo => repo.GetById(1))
                .ReturnsAsync((UserEntity?)null);

            var result = await _service.GetById(1);

            Assert.Null(result);
        }

        //[Fact]
        //public async Task Insert_ReturnsUserDto_WhenInsertIsSuccessful()
        //{
        //    var dto = new UserDto { Email = "new@test.com", UserName = "NewUser" };
        //    var entity = new UserEntity { Id = 1, Email = "new@test.com", UserName = "NewUser" };

        //    _mockRepository.Setup(repo => repo.Insert(It.IsAny<UserEntity>()))
        //        .ReturnsAsync(entity);

        //    var result = await _service.Insert(null, dto);

        //    Assert.NotNull(result);
            
        //    Assert.Equal("new@test.com", result.Email);
        //}

        
        //[Fact]
        //public async Task Update_ReturnsUserDto_WhenUpdateIsSuccessful()
        //{
        //    var dto = new UserDto { Id = 1, Email = "updated@test.com", UserName = "UpdatedUser" };
        //    var entity = new UserEntity { Id = 1, Email = "updated@test.com", UserName = "UpdatedUser" };

        //    _mockRepository.Setup(repo => repo.Update(1, It.IsAny<UserEntity>()))
        //        .ReturnsAsync(entity);

        //    var result = await _service.Update(1, dto);

        //    Assert.NotNull(result);
        //    Assert.Equal("updated@test.com", result.Email);
        //}

        [Fact]
        public async Task Delete_ReturnsTrue_WhenDeleteIsSuccessful()
        {
            _mockRepository.Setup(repo => repo.Delete(1))
                .ReturnsAsync(true);

            var result = await _service.Delete(1);

            Assert.True(result);
        }

        [Fact]
        public async Task GetByEmail_ReturnsUserDto_WhenUserExists()
        {
            var user = new UserEntity { Id = 1, Email = "test@test.com" };
            var pagingResult = new PagingResult<UserEntity>
            {
                Items = new List<UserEntity> { user },
                TotalCount = 1
            };

            _mockRepository.Setup(repo => repo.Find(It.IsAny<Expression<Func<UserEntity, bool>>>(), 0, 1))
                .ReturnsAsync(pagingResult);

            var result = await _service.GetByEmail("test@test.com");

            Assert.NotNull(result);
            Assert.Equal("test@test.com", result.Email);
        }

        [Fact]
        public async Task GetByEmail_ReturnsNull_WhenUserDoesNotExist()
        {
            var pagingResult = new PagingResult<UserEntity>
            {
                Items = new List<UserEntity>(),
                TotalCount = 0
            };

            _mockRepository.Setup(repo => repo.Find(It.IsAny<Expression<Func<UserEntity, bool>>>(), 0, 1))
                .ReturnsAsync(pagingResult);

            var result = await _service.GetByEmail("test@test.com");

            Assert.Null(result);
        }

        [Fact]
        public async Task Insert_ReturnsDto_WhenCreateSucceeds()
        {
            var dto = new DTO.UserDto { Email = "new@test.com", UserName = "NewUser" };
            _mockUserManager.Setup(m => m.CreateAsync(It.IsAny<UserEntity>(), It.IsAny<string>()))
                .ReturnsAsync(Microsoft.AspNetCore.Identity.IdentityResult.Success);

            var result = await _service.Insert(null, dto);

            Assert.NotNull(result);
            Assert.Equal("new@test.com", result!.Email);
        }

        [Fact]
        public async Task Insert_ReturnsNull_WhenCreateFails()
        {
            var dto = new DTO.UserDto { Email = "bad@test.com", UserName = "BadUser" };
            var failed = Microsoft.AspNetCore.Identity.IdentityResult.Failed(new Microsoft.AspNetCore.Identity.IdentityError { Description = "err" });
            _mockUserManager.Setup(m => m.CreateAsync(It.IsAny<UserEntity>(), It.IsAny<string>())).ReturnsAsync(failed);

            var result = await _service.Insert(null, dto);

            Assert.Null(result);
        }

        [Fact]
        public async Task AddServer_Throws_WhenUserNotFound()
        {
            _mockUserManager.Setup(m => m.FindByEmailAsync(It.IsAny<string>())).ReturnsAsync((UserEntity?)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.AddServer("noone@test.com", "http://x"));
        }

        [Fact]
        public async Task UpdateUserInfo_ReturnsFalse_WhenUserNotFound()
        {
            _mockUserManager.Setup(m => m.FindByIdAsync(It.IsAny<string>())).ReturnsAsync((UserEntity?)null);

            var (success, errors) = await _service.UpdateUserInfo(99, new DTO.Auth.UpdateUserInfoDto());
            Assert.False(success);
            Assert.Contains("User not found", errors!);
        }
    }
}
