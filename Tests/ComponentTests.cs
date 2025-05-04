using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Bunit;
using Xunit;

namespace VintageComputerCatalog.Web.Tests
{
    public class ComponentTests : TestContext
    {
        [Fact]
        public void ComputerList_ShouldRenderCorrectly()
        {
            // Arrange
            var component = RenderComponent<ComputerList>();

            // Act
            var renderedMarkup = component.Markup;

            // Assert
            Assert.Contains("Computer List", renderedMarkup);
        }

        [Fact]
        public void ComputerEditor_ShouldRenderCorrectly()
        {
            // Arrange
            var component = RenderComponent<ComputerEditor>();

            // Act
            var renderedMarkup = component.Markup;

            // Assert
            Assert.Contains("Add/Edit Computer", renderedMarkup);
        }

        [Fact]
        public void ImageUpload_ShouldRenderCorrectly()
        {
            // Arrange
            var component = RenderComponent<ImageUpload>();

            // Act
            var renderedMarkup = component.Markup;

            // Assert
            Assert.Contains("Upload Image", renderedMarkup);
        }
    }
}