Scriptname GooBelt_JournalScript extends ObjectReference

GooBelt_QuestController Property GooProtection Auto

Event OnRead()
    if GooProtection
        GooProtection.JournalRead()
    endif
EndEvent
