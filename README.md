# RunelineResourceIdentifier
This is a mod for [Runeline](https://store.steampowered.com/app/4371150/Runeline/) which adds a resource identifying module. 
This module adds a new `IDENTIFY` operation which scans an item in a slot, and writes its type into `DAT`. The IDs are derived
from the game's resource registry, so each item has a distinct ID. 

Each ID also gets an associated label, which is `R_` + the item's in-game ID, so things like `R_WOOD` or `R_ORE`. For a full
list of item IDs (in 0.6.3 at least), you can look in [LABELS.md](LABELS.md)

Here's an example of it being used for a machine which sorts ore from everything else:
![](images/machine.png)
![](images/code.png)

## Building
If you want to built this manually and then install it, you do so by running:
```sh
dotnet build -p:GameManaged="ManagedPath"
dotnet build --target:InstallMod -p:GameManaged="ManagedPath"
```

With managed path being the path to the Managed folder in your Runeline installation. This is typically
```
C:/Program Files (x86)/Steam/steamapps/common/Runeline/Runeline_Data/Managed
```
on Windows and 
```
~/Library/Application Support/Steam/steamapps/common/Runeline.app/Contents/Resources/Data/Managed
```
on Mac.
