using Labyrinth.Crawl;
using Labyrinth.Tiles;

namespace Labyrinth.Explore;

public class Explorer(ICrawler crawler, Random? random = null)
{
    private readonly Random _random = random ?? new Random();

    public event EventHandler<CrawlingEventArgs>? PositionChanged;

    public event EventHandler<CrawlingEventArgs>? DirectionChanged;

    public bool GetOut(int n)
    {
        for (var i = 0; i < n && crawler.FacingTile is not Outside; i++)
        {
            switch (_random.Next(3))
            {
                case 0 when crawler.FacingTile.IsTraversable:
                    crawler.Walk();
                    Raise(PositionChanged);
                    break;
                case 1:
                    crawler.Direction.TurnLeft();
                    Raise(DirectionChanged);
                    break;
                default:
                    crawler.Direction.TurnRight();
                    Raise(DirectionChanged);
                    break;
            }
        }
        return crawler.FacingTile is Outside;
    }

    // The direction is cloned because the crawler keeps turning the same instance after the event.
    private void Raise(EventHandler<CrawlingEventArgs>? handler) =>
        handler?.Invoke(this, new CrawlingEventArgs(crawler.X, crawler.Y, (Direction)crawler.Direction.Clone()));
}
