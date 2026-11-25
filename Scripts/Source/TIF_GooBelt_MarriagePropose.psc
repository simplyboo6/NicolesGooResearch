Scriptname TIF_GooBelt_MarriagePropose extends TopicInfo

GooBelt_NicoleMarriageScript Property Marriage Auto
; Vanilla's courting quest RelationshipMarriage (074793), its LoveInterest alias (0) and the factions vanilla's yes-INFO TIF__000CDA0A uses.
Quest Property RelationshipMarriage Auto
ReferenceAlias Property LoveInterest Auto
Faction Property MarriageAskedFaction Auto
; Not on her NPC record: the wedding quests fill their love-interest alias only for PotentialMarriageFaction, and JobMiscFaction
; makes the stage-10 SpouseShop skip the store (RelationshipMarriageSpouseHouseScript.psc:196-198).
Faction Property PotentialMarriageFaction Auto
Faction Property JobMiscFaction Auto
Keyword Property GagKeyword Auto

; Same as vanilla's TIF__000CDA0A, plus the two factions and our state.
Function Fragment_0(ObjectReference akSpeakerRef)
    Actor loc_nicole = akSpeakerRef as Actor
    loc_nicole.AddToFaction(PotentialMarriageFaction)
    loc_nicole.AddToFaction(JobMiscFaction)
    loc_nicole.AddToFaction(MarriageAskedFaction)
    LoveInterest.ForceRefTo(loc_nicole)
    RelationshipMarriage.SetStage(20)
    Marriage.SetMarriageState(Marriage.StateEngaged)
    ; Snapshot now: booking starts the wedding quest, whose dismissal can land before any hourly tick sees her following.
    Marriage.RecordFollowing()
    if Game.GetPlayer().WornHasKeyword(GagKeyword)
        Debug.Notification("You can't speak the wedding vows while you're gagged.")
    endif
EndFunction
