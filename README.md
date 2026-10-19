# Ziron's "Any Tank Any Campaign" - REWRITTEN! 

This mod serves to allow the user to fully customise their campaigns with precise detail rather than ATAC's crude and ineffective method of trying to actually
replace a vehicle that spawns in an a mission. 

ZATACR for short, this mod utilises the games' actual TheaterMetaData component to tweak campaign spawns *dynamically* and the correct way the GHPC devs intended.
A short explanation of the stats you can change and how they work: 
1. PREVALENCE = HOW OFTEN A VEHICLE IS PICKED.
This is the main setting to change if you want more or fewer of a particular tank.
Higher value = more likely to appear. Lower value = less likely to appear.
0 = gives the vehicle no selection weight, effectively disabling it from normal spawn selection. 
This is NOT a percentage chance, and it does not guarantee a specific number of tanks per mission.

EXAMPLE: Want more M60A3 TTS tanks? Increase their Prevalence.
Want fewer? Decrease it. Want them to stop appearing? Set it to 0.
A higher value makes a tank more likely to be picked, but does not guarantee that it will spawn.

2. BLOCKUNTILMISSIONSCOMPLETED = WHEN A VEHICLE BECOMES AVAILABLE.
0 = can appear from the beginning of the campaign.
3 = cannot be selected until 3 campaign missions have been completed.

IMPORTANT: These settings do different jobs. Prevalence affects how likely a vehicle is to be selected;
BlockUntilMissionsCompleted controls when it becomes eligible.
Actual spawns still depend on the mission, available vehicles and other campaign conditions.

FOR MOST USERS: Change Prevalence to control how common your favourite tanks are.
Leave the mission unlock setting at 0 unless you want the vehicle to appear later in the campaign.
