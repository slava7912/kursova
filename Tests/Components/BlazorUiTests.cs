using Bunit;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http;
using Xunit;
using Microsoft.AspNetCore.Components;
using Bunit.TestDoubles;
using WebUI.Pages; 

namespace Tests.Components
{
    public class BlazorUiTests : BunitContext 
    {
        [Fact]
        public void ProfilePage_ShouldRenderHeader()
        {
            // Arrange
            this.Services.AddSingleton<NavigationManager>(new MockNavigationManager());
            this.JSInterop.Mode = JSRuntimeMode.Loose;

            // Act
            var cut = Render<Profile>();

            // Assert
            var header = cut.Find(".card-header");
            Assert.Contains("Особистий кабінет", header.TextContent);
        }

        [Fact]
        public void StatisticsPage_ShouldShowLoadingState()
        {
            // Arrange
            this.Services.AddSingleton<NavigationManager>(new MockNavigationManager());
            
            var mockHttp = new HttpClient(); 
            this.Services.AddSingleton<HttpClient>(mockHttp);

            // Act
            var cut = Render<Statistics>();

            // Assert
            Assert.Contains("Аналізуємо базу даних...", cut.Markup);
        }

        [Fact]
        public void ProfilePage_ShouldHaveChangePasswordButton()
        {
            // Arrange
            this.Services.AddSingleton<NavigationManager>(new MockNavigationManager());
            this.JSInterop.Mode = JSRuntimeMode.Loose;

            // Act
            var cut = Render<Profile>();

            // Assert
            // Шукаємо конкретно велику кнопку збереження за її класом w-100
            var button = cut.Find("button.w-100");
            Assert.Contains("Зберегти новий пароль", button.TextContent);
        }
    }

    // Допоміжний клас для імітації навігації в тестах
    public class MockNavigationManager : NavigationManager
    {
        public MockNavigationManager() => Initialize("http://localhost/", "http://localhost/");
        protected override void NavigateToCore(string uri, bool forceLoad) { }
    }
}