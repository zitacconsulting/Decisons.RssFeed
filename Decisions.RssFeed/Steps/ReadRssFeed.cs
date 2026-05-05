using CodeHollow.FeedReader;
using DecisionsFramework.Design.ConfigurationStorage.Attributes;
using DecisionsFramework.Design.Flow;
using DecisionsFramework.Design.Flow.CoreSteps;
using DecisionsFramework.Design.Flow.Mapping;
using DecisionsFramework.Design.Flow.Mapping.InputImpl;
using DecisionsFramework.Design.Properties;

namespace Decisions.RssFeed.Steps;

[AutoRegisterStep("Read RSS Feed", "Integration", "RSS")]
[Writable]
public class ReadRssFeed : BaseFlowAwareStep, ISyncStep, IDataConsumer, IDataProducer, IDefaultInputMappingStep
{
    [WritableValue]
    private int timeoutSeconds = 30;

    [WritableValue]
    private bool ignoreSslErrors;

    [WritableValue]
    private bool includeFeedInfo;

    [WritableValue]
    private bool showOutcomeForNoResults;

    [PropertyClassification(0, "Timeout (seconds)", new string[] { "Settings" })]
    public int TimeoutSeconds
    {
        get { return timeoutSeconds; }
        set { timeoutSeconds = value; }
    }

    [PropertyClassification(1, "Ignore SSL Errors", new string[] { "Settings" })]
    public bool IgnoreSslErrors
    {
        get { return ignoreSslErrors; }
        set { ignoreSslErrors = value; }
    }

    [PropertyClassification(0, "Include Feed Info in Done Outcome", new string[] { "Outcomes" })]
    public bool IncludeFeedInfo
    {
        get { return includeFeedInfo; }
        set
        {
            includeFeedInfo = value;
            this.OnPropertyChanged("OutcomeScenarios");
        }
    }

    [PropertyClassification(1, "Show Outcome for No Results", new string[] { "Outcomes" })]
    public bool ShowOutcomeForNoResults
    {
        get { return showOutcomeForNoResults; }
        set
        {
            showOutcomeForNoResults = value;
            this.OnPropertyChanged("OutcomeScenarios");
        }
    }

    public IInputMapping[] DefaultInputs
    {
        get
        {
            return new IInputMapping[]
            {
                new IgnoreInputMapping() { InputDataName = "Max Items" }
            };
        }
    }

    public DataDescription[] InputData
    {
        get
        {
            return new DataDescription[]
            {
                new DataDescription((DecisionsType)new DecisionsNativeType(typeof(string)), "Feed URL"),
                new DataDescription((DecisionsType)new DecisionsNativeType(typeof(int?)), "Max Items"),
            };
        }
    }

    public override OutcomeScenarioData[] OutcomeScenarios
    {
        get
        {
            var outcomes = new List<OutcomeScenarioData>();

            if (includeFeedInfo)
            {
                outcomes.Add(new OutcomeScenarioData("Done",
                    new DataDescription(typeof(RssFeedItem), "Feed Items", true),
                    new DataDescription(typeof(RssFeedInfo), "Feed Info", false)));
            }
            else
            {
                outcomes.Add(new OutcomeScenarioData("Done",
                    new DataDescription(typeof(RssFeedItem), "Feed Items", true)));
            }

            if (showOutcomeForNoResults)
                outcomes.Add(new OutcomeScenarioData("No Results"));

            outcomes.Add(new OutcomeScenarioData("Error",
                new DataDescription(typeof(string), "Error Message")));

            return outcomes.ToArray();
        }
    }

    public ResultData Run(StepStartData data)
    {
        string? feedUrl = data.Data["Feed URL"] as string;
        int? maxItems = data.Data["Max Items"] as int?;

        try
        {
            var feed = FeedHelper.Read(feedUrl!, timeoutSeconds, ignoreSslErrors);

            IEnumerable<FeedItem> source = feed.Items;
            if (maxItems.HasValue)
                source = source.Take(maxItems.Value);

            var items = source.Select(i => new RssFeedItem(i)).ToArray();

            if (showOutcomeForNoResults && items.Length == 0)
                return new ResultData("No Results");

            var result = new Dictionary<string, object>
            {
                { "Feed Items", items }
            };

            if (includeFeedInfo)
                result["Feed Info"] = new RssFeedInfo(feed);

            return new ResultData("Done", result);
        }
        catch (Exception e)
        {
            return new ResultData("Error", new Dictionary<string, object>
            {
                { "Error Message", e.ToString() }
            });
        }
    }
}
