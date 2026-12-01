using System;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using GameOff2026.Boot.Domain.UseCase;
using GameOff2026.Common.Application;
using NUnit.Framework;

namespace GameOff2026.Tests.EditMode.Boot.Domain.UseCase
{
    [TestFixture]
    public sealed class DisplayNameUseCaseTests
    {
        private DisplayNameUseCase _useCase;

        [SetUp]
        public void SetUp()
        {
            _useCase = new DisplayNameUseCase();
        }

        [TearDown]
        public void TearDown()
        {
            ((IDisposable)_useCase).Dispose();
        }

        [Test]
        public async Task DecideAsync_WhenNameIsHandled_ReturnsDisplayName()
        {
            var task = _useCase.DecideAsync(CancellationToken.None).AsTask();

            _useCase.HandleDisplayName("Player1");
            var actual = await task;

            Assert.AreEqual("Player1", actual.value);
        }

        [Test]
        public void DecideAsync_WhenNameIsBlank_ThrowsInvalidDisplayName()
        {
            var task = _useCase.DecideAsync(CancellationToken.None).AsTask();

            _useCase.HandleDisplayName(" ");

            Assert.ThrowsAsync<RetryExceptionVO>(async () => await task);
        }
    }
}
