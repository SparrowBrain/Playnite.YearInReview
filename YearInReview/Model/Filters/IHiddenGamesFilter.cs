using Playnite.SDK.Models;
using System.Collections.Generic;

namespace YearInReview.Model.Filters
{
	public interface IHiddenGamesFilter
	{
		IReadOnlyCollection<Game> RemoveHiddenGamesIfNeeded(IEnumerable<Game> games);
	}
}