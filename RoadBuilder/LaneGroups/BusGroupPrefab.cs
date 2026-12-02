using Game.Prefabs;

using RoadBuilder.Domain.Components.Prefabs;
using RoadBuilder.Domain.Enums;

namespace RoadBuilder.LaneGroups
{
	public class BusGroupPrefab : BaseLaneGroupPrefab
	{
		private const string OptionName = "Lane Width";
		private const string OptionName2 = "Transport Option";

		public override bool Initialize()
		{
			Prefab!.Options = new RoadBuilderLaneOption[]
			{
				new()
				{
					DefaultValue = "3m",
					Type = LaneOptionType.LaneWidth,
					Name = OptionName,
					Options = new RoadBuilderLaneOptionValue[]
					{
						new() { Value = "3m" },
						new() { Value = "4m" },
					}
				},
				new()
				{
					DefaultValue = "",
					Name = OptionName2,
					Options = new RoadBuilderLaneOptionValue[]
					{
						new()
						{
							Value = "",
							ThumbnailUrl = "coui://roadbuildericons/RB_BusWhite.svg"
						},
						new()
						{
							Value = "Tram",
							ThumbnailUrl = "coui://roadbuildericons/RB_TramWhite.svg"
						},
					}
				},
			};

			Prefab.AddOrGetComponent<RoadBuilderLaneInfo>()
				.WithRequireNone(RoadCategory.NonAsphalt)
				.WithColor(204, 83, 71, 200)
				.WithFrontThumbnail("coui://roadbuildericons/RB_BusFront.svg")
				.WithBackThumbnail("coui://roadbuildericons/RB_BusRear.svg")
				.AddLaneThumbnail("coui://roadbuildericons/Thumb_BusLane.svg");

			Prefab.AddOrGetComponent<UIObject>().m_Icon = "coui://roadbuildericons/RB_Bus_Centered.svg";

			SetUp(Sections!["RB Public Transport Lane Section 3 - Tram Option"], "3m", "Tram").AddOrGetComponent<RoadBuilderLaneInfo>().WithFrontThumbnail("coui://roadbuildericons/RB_BusTramFront.svg").WithBackThumbnail("coui://roadbuildericons/RB_BusTramRear.svg");
			SetUp(Sections!["RB Public Transport Lane Section 4 - Tram Option"], "4m", "Tram").AddOrGetComponent<RoadBuilderLaneInfo>().WithFrontThumbnail("coui://roadbuildericons/RB_BusTramFront.svg").WithBackThumbnail("coui://roadbuildericons/RB_BusTramRear.svg");
			SetUp(Sections!["RB Public Transport Lane Section 3"], "3m", "");
			SetUp(Sections!["RB Public Transport Lane Section 4"], "4m", "");

			SetUp(Sections!["Public Transport Lane Section 3 - Tram Option"], "3m", "Tram", false);
			SetUp(Sections!["Public Transport Lane Section 4 - Tram Option"], "4m", "Tram", false);

			return true;
		}

		private NetSectionPrefab SetUp(NetSectionPrefab prefab, string value, string value2, bool link = true)
		{
			var laneInfo = link ? prefab.AddOrGetComponent<RoadBuilderLaneGroup>() : prefab.AddOrGetComponent<RoadBuilderVanillaLaneGroup>();
			laneInfo.GroupPrefab = Prefab;
			laneInfo.Combination = new LaneOptionCombination[]
			{
				new()
				{
					OptionName = OptionName,
					Value = value
				},
				new()
				{
					OptionName = OptionName2,
					Value = value2
				}
			};

			return prefab;
		}
	}
}
