using Microsoft.AspNetCore.Mvc;
using Moq;
using MusicLibraryApp.Application.Interfaces;
using MusicLibraryApp.Domain.Entities;
using MusicLibraryApp.Web.Controllers;
using Xunit;

namespace MusicLibraryApp.Tests
{
    public class SongControllerTests
    {
        private readonly Mock<ISongRepository> _mockRepo;
        private readonly SongController _controller;

        public SongControllerTests()
        {
            
            _mockRepo = new Mock<ISongRepository>();

           
            _controller = new SongController(_mockRepo.Object);
        }

        [Fact]
        public async Task Index_ReturnsViewResult_WithListOfSongs()
        {
            
            var testSongs = new List<Song>
            {
                new Song { Id = 1, Title = "Song 1", Artist = "Artist 1" },
                new Song { Id = 2, Title = "Song 2", Artist = "Artist 2" }
            };

            
            _mockRepo.Setup(repo => repo.GetAllAsync(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(testSongs);

            
            var result = await _controller.Index(null, null);

 
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<IEnumerable<Song>>(viewResult.ViewData.Model);
            Assert.Equal(2, model.Count());
        }

        [Fact]
        public async Task Create_Post_RedirectsToIndex_WhenModelStateIsValid()
        {
           
            var newSong = new Song { Title = "New Song", Artist = "New Artist" };

            
            var result = await _controller.Create(newSong);

            
            var redirectToActionResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectToActionResult.ActionName);

            
            _mockRepo.Verify(repo => repo.AddAsync(newSong), Times.Once);
        }
        [Fact]
        public async Task Edit_Get_ReturnsViewResult_WithSong_WhenSongExists()
        {
            
            var testSong = new Song { Id = 1, Title = "Test Song", Artist = "Artist" };
            _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(testSong);

        
            var result = await _controller.Edit(1);

          
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<Song>(viewResult.ViewData.Model);
            Assert.Equal(1, model.Id);
        }

        [Fact]
        public async Task Edit_Post_RedirectsToIndex_WhenModelStateIsValid()
        {
           
            var existingSong = new Song { Id = 1, Title = "Updated Title", Artist = "Artist" };

           
            var result = await _controller.Edit(1, existingSong);

          
            var redirectToActionResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectToActionResult.ActionName);
            _mockRepo.Verify(repo => repo.UpdateAsync(existingSong), Times.Once);
        }
    }
}