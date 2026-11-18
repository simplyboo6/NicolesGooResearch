Scriptname GooBelt_PureGooSuitBossAlias extends ReferenceAlias
{Tells The Pure Goo Suit quest when the leader of the ruin dies.}

Event OnDeath(Actor akKiller)
    GooBelt_PureGooSuitQuestScript loc_quest = GetOwningQuest() as GooBelt_PureGooSuitQuestScript
    if loc_quest
        loc_quest.BossKilled()
    endif
EndEvent
