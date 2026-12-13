# Ziron's "Any Tank Any Campaign" - REWRITTEN! 

This mod was created to revive a now-dead-and-abandoned mod that allowed the user to fully customise their campaigns with any vehicle they wanted, however ATAC's crude and ineffective method of trying to actually
replace a vehicle that spawns in an a mission has been omitted and replaced with a brand-new, fully adaptive system that works around the games vanilla systems.

'Zirons Any Tank Any Campaign Rewrite', "ZATACR" for short, utilises the games' actual TheaterMetaData component to tweak campaign spawns *dynamically*, the correct way the GHPC devs intended for vehicles
to be added to the games' campaign system.
A short explanation of the stats you can change and how they work: 

# PREVALENCE = HOW OFTEN A VEHICLE IS PICKED.
This is the main setting to change if you want more or fewer of a particular tank.
Higher value = more likely to appear. Lower value = less likely to appear.
0 = gives the vehicle no selection weight, effectively disabling it from normal spawn selection. 
This is NOT a percentage chance, and it does not guarantee a specific number of tanks per mission.

EXAMPLE: Want more M60A3 TTS tanks? Increase their Prevalence.
Want fewer? Decrease it. Want them to stop appearing? Set it to 0.
A higher value makes a tank more likely to be picked, but does not guarantee that it will spawn.

# BLOCKUNTILMISSIONSCOMPLETED = WHEN A VEHICLE BECOMES AVAILABLE.
Self explanatory, blocks a vehicle from spawning until this many missions has been completed.
0 = can appear from the beginning of the campaign.
3 = cannot be selected until 3 campaign missions have been completed.
