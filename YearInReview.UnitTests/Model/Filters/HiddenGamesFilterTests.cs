using AutoFixture.Xunit2;
using Playnite.SDK.Models;
using System.Collections.Generic;
using TestTools.Shared;
using Xunit;
using YearInReview.Model.Filters;
using YearInReview.Settings;
using YearInReview.Settings.MVVM;

namespace YearInReview.UnitTests.Model.Filters
{
	public class HiddenGamesFilterTests
	{
		[Theory]
		[AutoFakeItEasyData]
		public void RemoveHiddenGamesIfNeeded_SettingsIncludeHiddenGames_ReturnsHiddenGames(
			[Frozen] ISettingsViewModel settingsViewModel,
			[Frozen] HiddenGamesFilter sut,
			YearInReviewSettings settings,
			List<Game> games)
		{
			// Arrange
			foreach (var game in games)
			{
				game.Hidden = true;
			}

			settingsViewModel.Settings = settings;
			settings.ExcludeHiddenGames = false;

			// Act
			var result = sut.RemoveHiddenGamesIfNeeded(games);

			// Assert
			Assert.Equal(games.Count, result.Count);
		}

		[Theory]
		[AutoFakeItEasyData]
		public void RemoveHiddenGamesIfNeeded_SettingsExcludeHiddenGames_DoesNotReturnHiddenGames(
			[Frozen] ISettingsViewModel settingsViewModel,
			[Frozen] HiddenGamesFilter sut,
			YearInReviewSettings settings,
			List<Game> games)
		{
			// Arrange
			foreach (var game in games)
			{
				game.Hidden = true;
			}

			settingsViewModel.Settings = settings;
			settings.ExcludeHiddenGames = true;

			// Act
			var result = sut.RemoveHiddenGamesIfNeeded(games);

			// Assert
			Assert.Empty(result);
		}

		[Theory]
		[InlineAutoFakeItEasyData(false)]
		[InlineAutoFakeItEasyData(true)]
		public void RemoveHiddenGamesIfNeeded_EitherWay_ReturnsNonHiddenGames(
			bool excludeHiddenGames,
			[Frozen] ISettingsViewModel settingsViewModel,
			[Frozen] HiddenGamesFilter sut,
			YearInReviewSettings settings,
			List<Game> games)
		{
			// Arrange
			foreach (var game in games)
			{
				game.Hidden = false;
			}

			settingsViewModel.Settings = settings;
			settings.ExcludeHiddenGames = excludeHiddenGames;

			// Act
			var result = sut.RemoveHiddenGamesIfNeeded(games);

			// Assert
			Assert.Equal(games.Count, result.Count);
		}
	}
}