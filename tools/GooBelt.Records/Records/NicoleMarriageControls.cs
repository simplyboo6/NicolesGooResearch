using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Nicole's Ring, batch B5 (docs/spec/quests/nicoles-ring.md "Device controls", "Barks"): the seven topics GooBelt_NicoleMarriageScript has Nicole
// say with Say after a change or when the sealed collar is chosen. Each is a Miscellaneous topic of the marriage quest with one INFO that
// needs GetIsID Nicole (which also makes VoiceManifest voice it) and one response.
internal static partial class Dialogue
{
    // Topic, INFO, topic editor ID, INFO editor ID and line, in the script's Bark* property order.
    internal static readonly (string Property, FormKey Topic, FormKey Info, string EditorId, string Line)[] MarriageControlBarks =
    [
        ("BarkApplying", FormIds.ControlsApplyingTopic, FormIds.ControlsApplyingInfo, "Applying", "Hold on. One piece at a time."),
        ("BarkBusy", FormIds.ControlsBusyTopic, FormIds.ControlsBusyInfo, "Busy", "I'm still being fitted. Give me a moment."),
        ("BarkOff", FormIds.ControlsOffTopic, FormIds.ControlsOffInfo, "Off", "I'll find something else to wear. Or not."),
        ("BarkWardsOff", FormIds.ControlsWardsOffTopic, FormIds.ControlsWardsOffInfo, "WardsOff",
            "The wards are down. Other people's toys can reach me now. Be sure that's what you want."),
        ("BarkWardsOn", FormIds.ControlsWardsOnTopic, FormIds.ControlsWardsOnInfo, "WardsOn",
            "Wards restored. Nothing gets locked on me unless you say so."),
        ("BarkHood", FormIds.ControlsHoodTopic, FormIds.ControlsHoodInfo, "Hood", "I'll decide when I need the hood. I usually do."),
        ("BarkCollar", FormIds.ControlsCollarTopic, FormIds.ControlsCollarInfo, "Collar", "Not the collar. Never the collar."),
    ];

    private static void BuildMarriageControlBarks(SkyrimMod mod, Quest quest, Npc nicole, ScriptEntry marriageScript)
    {
        foreach (var (property, topicKey, infoKey, name, line) in MarriageControlBarks)
        {
            var topic = mod.DialogTopics.AddNew().WithFormKey(topicKey);
            topic.EditorID = $"GooBelt_NicoleControls{name}Topic";
            topic.Version2 = 3;
            topic.Priority = 50;
            topic.Quest = new FormLinkNullable<IQuestGetter>(quest.FormKey);
            topic.Category = DialogTopic.CategoryEnum.Misc;
            topic.Subtype = DialogTopic.SubtypeEnum.Custom;
            topic.SubtypeName = "CUST";
            var info = NewNicoleInfo(mod, topic, infoKey, $"GooBelt_NicoleControls{name}Info", nicole, goodbye: false, line);
            topic.Responses.Add(info);
            marriageScript.Properties.Add(BuildHelpers.ObjectProperty(property, topicKey));
        }
    }
}
