using Playnite.SDK.Models;
using System.Collections.Generic;
using System.Linq;
using YearInReview.Settings.MVVM;

namespace YearInReview.Model.Filters
{
	public class HiddenGamesFilter : IHiddenGamesFilter
	{
		private readonly ISettingsViewModel _settingsViewModel;

		public HiddenGamesFilter(ISettingsViewModel settingsViewModel)
		{
			_settingsViewModel = settingsViewModel;
		}

		public IReadOnlyCollection<Game> RemoveHiddenGamesIfNeeded(IEnumerable<Game> games)
		{
			var excludeHiddenGames = _settingsViewModel.Settings.ExcludeHiddenGames;

			return excludeHiddenGames
				? games.Where(x => !x.Hidden).ToList()
				: games.ToList();
		}
	}
}