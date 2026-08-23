# HSEEP Exercise Planner Installation Guide

*Get the app running on Windows, macOS, or Linux — step by step, in plain language.*

*Generated August 22, 2026 · Markdown is the living source of truth.*


---


# 1. Before You Begin

*What the HSEEP Exercise Planner is, and the short version of getting it running.*

> **IN A NUTSHELL** — 1) Install **.NET** (a free Microsoft runtime) — one download. 2) Get the **HSEEP Exercise Planner** (a download or a copy of the project folder). 3) Start it with a **single command**, or by double-clicking the app once it is built. 4) The app opens to a guided screen. 5) Your exercises save as files **you own** — no account, no internet, nothing sent anywhere. The rest of this guide just spells out each of those steps for Windows, macOS, and Linux.


## What you are installing

The **HSEEP Exercise Planner** is a **desktop app** for planning FEMA **Homeland Security Exercise and Evaluation Program (HSEEP)** exercises. You enter the exercise information **once**, and the app generates every required HSEEP document from it — the Situation Manual, Exercise Plan, Controller/Evaluator Handbook, Master Scenario Events List, After-Action Report / Improvement Plan, and more — instead of re-typing the same facts across a stack of Word files.

It runs entirely on **your own computer**. There is no account to create, no monthly fee, and no server in the cloud. Your exercises are ordinary files you keep, back up, and move around like any other document. The app never sends anything over the internet on its own.

> **NOT FEMA** — This is an independent tool that follows HSEEP doctrine. It is **not affiliated with, or endorsed by, FEMA**.


## What you need

Almost any computer from the last decade will run it comfortably. Here is the whole checklist:

| You need | Details |
| --- | --- |
| A computer | **Windows** 10 or 11, **macOS** 12 or newer, or a modern **Linux** desktop. Any of the three works — the app is the same on all of them. |
| The **.NET** runtime | A free Microsoft component the app runs on. Chapter 2 installs it — one download. **.NET** stands for the framework the app is written for; you do not need to know anything about it beyond installing it. |
| The app itself | Either a released download, or a copy of the project folder you build once. Chapter 3 covers getting it; Chapter 4 covers starting it. |
| About 15 minutes | Most of that is the .NET download. After the first time, starting the app takes seconds. |

You do **not** need to be technical. Every command in this guide is written out in full — you copy it, paste it, and press Enter. Wherever you would see something on screen, this guide tells you what to look for.

> **TIP** — If you are not sure which Windows or macOS version you have, that is fine — the app runs on all supported versions and the steps are the same. Just follow the section for your kind of computer (Windows, macOS, or Linux) when the guide splits by platform.


## How the rest of this guide is laid out

- **Chapter 2 — Install .NET:** the one free component to install first, for each operating system.
- **Chapter 3 — Get the App:** download or copy the app onto your computer.
- **Chapter 4 — Start the App:** run it on Windows, macOS, or Linux — including how to get past the “unknown publisher” security prompts on a downloaded build.
- **Chapter 5 — First Run & Your Files:** what you see the first time, and where your exercises and settings live.
- **Chapter 6 — Troubleshooting:** the handful of things that can go wrong, and the exact fix for each.


# 2. Install .NET

*The one free Microsoft component the app runs on — install it once per computer.*

> **IN A NUTSHELL** — Install the **.NET 10 SDK** — a free Microsoft download. On Windows, one installer. On a Mac, one installer. On Linux, one script or package. Then type **`dotnet --version`** to confirm it prints a number starting with **`10.`**


## What .NET is, in one line

**.NET** (say “dot-net”) is a free framework from Microsoft that the app is built on — like the engine a car needs to run. You install it once; every .NET app on your computer then shares it. The **SDK** (Software Development Kit) is the version of .NET that can both **run** and **build** the app, which is what you want here.

> **WHICH VERSION** — Install **.NET 10** (the current long-term-support version). If you already have it, you can skip this whole chapter — jump to Chapter 3.


## Windows

You have two easy options. Option A is a normal installer; Option B is a single command if you like the Windows Terminal.


### Option A — the installer (simplest)

1. Open a web browser and go to **https://dotnet.microsoft.com/download** .
2. Click the button for the **.NET 10.0** **SDK**, **x64** (for almost all PCs). A file named something like **`dotnet-sdk-10.0.xxx-win-x64.exe`** downloads.
3. Double-click the downloaded file. If Windows shows a blue **“Windows protected your PC”** box, click **More info**, then **Run anyway** — this is Microsoft's own installer.
4. Click **Install**, approve the permission prompt, and wait for **“Installation successful.”** Click **Close**.


### Option B — one command

If you prefer, open **Windows Terminal** (press the Start button, type **Terminal**, press Enter) and run:

```
winget install Microsoft.DotNet.SDK.10
```


## macOS

1. Open a web browser and go to **https://dotnet.microsoft.com/download** .
2. Click the **.NET 10.0** **SDK** button, choosing **Arm64** for Apple-silicon Macs (M1/M2/M3 and newer) or **x64** for older Intel Macs. If you are unsure, click the Apple menu → **About This Mac**: “Apple M…” means Arm64.
3. Open the downloaded **`.pkg`** file and follow the prompts — **Continue**, **Agree**, **Install**, then your password.
4. Wait for **“The installation was successful.”** and click **Close**.

> **HOMEBREW USERS** — If you use Homebrew, one command does it instead: **`brew install dotnet-sdk`** (then confirm it is version 10 with the check below).


## Linux

On most desktop Linux distributions, Microsoft's install script is the reliable path. Open a terminal and run these two lines:

```
wget https://dot.net/v1/dotnet-install.sh -O dotnet-install.sh
bash dotnet-install.sh --channel 10.0
```

That installs .NET into your home folder. Add it to your path so the `dotnet` command is found (paste this line, then close and reopen the terminal):

```
echo 'export PATH="$HOME/.dotnet:$PATH"' >> ~/.bashrc
```

> **NOTE** — Some distributions offer .NET through their own package manager (for example **`sudo apt install dotnet-sdk-10.0`** on recent Ubuntu). That works too — just make sure the version is **10**.


## Confirm it worked

On any of the three systems, open a terminal (Windows Terminal, the macOS **Terminal** app, or your Linux terminal) and type:

```
dotnet --version
```

You should see a version number that starts with **`10.`** (for example `10.0.100`). If you do, .NET is installed and you are ready for Chapter 3.


## Troubleshooting

| Symptom | What to do |
| --- | --- |
| **`dotnet` is not recognized / command not found** | The terminal was open before you installed .NET, or the path is not set. Close every terminal window and open a fresh one, then try `dotnet --version` again. On Linux, make sure you ran the `echo … >> ~/.bashrc` line and reopened the terminal. |
| The version starts with **8 or 9**, not 10 | An older .NET is installed. That is fine — you can have several side by side. Install the .NET **10** SDK from the steps above; the app will pick 10 automatically. |
| **“Windows protected your PC”** on the installer | That warning appears for many downloaded installers. Since this is Microsoft's own .NET installer from dotnet.microsoft.com, click **More info → Run anyway**. |
| Download page looks different | Microsoft occasionally changes the layout. Look for the newest **SDK** tile labeled **10.0** and the download that matches your system (x64, or Arm64 on Apple silicon). |


# 3. Get the App

*Put a copy of the app on your computer — a download or a folder copy.*

> **IN A NUTSHELL** — Get the **project folder** onto your computer — either download it as a **ZIP** and unzip it, or copy the folder from someone who has it. Keep the whole folder together: the official **FEMA templates** live inside it, and the app needs them to generate documents.


## What “getting the app” means

The app comes as a **project folder** — a single folder containing the program and the official FEMA template library it fills in. You will start it from that folder in the next chapter. There is nothing to “install” into Windows or macOS; the folder *is* the app.

> **NOTE** — A pre-built, double-click installer is planned for a later release. Until then, running from the project folder (this chapter and the next) is the supported path, and it works the same on all three operating systems.


## Option A — download a ZIP

1. In a web browser, open the project's page (the repository or download link you were given).
2. Find the **green Code button** (or a **Download** link) and choose **Download ZIP**. A file such as **`HSEEP-Exercise-Planner.zip`** downloads.
3. Find the downloaded ZIP (usually in your **Downloads** folder). Right-click it and choose **Extract All…** (Windows) or double-click it (macOS) to unzip.
4. Choose a home for it you will remember — for example **Documents\HSEEP-Exercise-Planner** on Windows, or your home folder on a Mac. The result is one folder with the app inside.

> **TIP** — Pick a permanent location before unzipping — for example your **Documents** folder. If you unzip inside the Downloads folder and later “clean up downloads,” you could delete the app by accident.


## Option B — copy the folder

If a colleague already has the project folder, you can simply copy it — for example from a USB drive or a shared drive — onto your own computer. Copy the **entire** folder, not just part of it (see the warning below about the templates).


## Option C — clone with Git (for the technically inclined)

If you use Git, one command fetches the project and makes future updates a one-line pull:

```
git clone <the repository URL you were given>
```


## What is inside the folder

You do not need to understand every folder — but two are worth knowing:

| Folder | What it is |
| --- | --- |
| **ExercisePlanner.UI** | The app itself — the part you start in Chapter 4. |
| **templates/hseep-2020** | The official **FEMA HSEEP templates** the app fills in to make your documents. This folder must stay with the app. |
| **docs** | This guide and the User &amp; Programming guides. |
| The other **ExercisePlanner.*** folders | The app's internal building blocks. You never touch these directly. |

> **KEEP THE TEMPLATES** — Do not move or delete the **templates/hseep-2020** folder, and do not separate it from the app. It holds FEMA's official document templates; without it, the app opens fine but cannot generate documents. If you ever copy the app somewhere else, copy the **whole** project folder.


## Troubleshooting

| Symptom | What to do |
| --- | --- |
| The ZIP will not extract | Move the ZIP out of Downloads to your desktop first, then extract. On Windows, right-click → **Extract All…**; on a Mac, double-click the ZIP. |
| I only see code files, no obvious “app” | That is expected — you start the app with a command in Chapter 4, not by hunting for an `.exe` yet. Note where you put the folder and continue. |
| I am not sure I copied everything | Re-copy the **entire** top-level project folder. The surest sign it is complete: it contains both an **ExercisePlanner.UI** folder and a **templates** folder. |


# 4. Start the App

*Run it on Windows, macOS, or Linux — and get past the security prompts on a downloaded build.*

> **IN A NUTSHELL** — Open a terminal **in the app folder** and run **one command**: **`dotnet run --project ExercisePlanner.UI`**. The first time takes a minute while it builds; after that the window opens in seconds. Prefer double-clicking? See “Make a shortcut” at the end of this chapter.


## Open a terminal in the app folder

Every platform starts the app with the same command, run from **inside the project folder** you set up in Chapter 3. First, open a terminal already pointed at that folder:

| System | How to open a terminal in the folder |
| --- | --- |
| **Windows** | Open **File Explorer**, go into the project folder. Click the **address bar**, type **`cmd`**, and press Enter — a command window opens already in that folder. (Or: right-click the folder → **Open in Terminal**.) |
| **macOS** | Open **Finder**, right-click the project folder → **New Terminal at Folder**. (If you do not see it, enable it once in **System Settings → Keyboard → Keyboard Shortcuts → Services → Files and Folders → New Terminal at Folder**.) |
| **Linux** | Open your file manager, go into the project folder, right-click in an empty area → **Open Terminal Here** (wording varies by desktop). |


## Run the app

In that terminal, type this exactly and press Enter:

```
dotnet run --project ExercisePlanner.UI
```

The **first** run prints a few lines while it builds — this is normal and can take a minute or two. When it finishes, the **HSEEP Exercise Planner** window opens. Leave the terminal open while you use the app; closing it closes the app.

> _[Figure: The HSEEP Exercise Planner main window on first launch, showing the step list on the left and the Basics step.]_

> **AFTER THE FIRST TIME** — Every later start is quick — the same one command, seconds to open. Want to avoid the command entirely? Jump to **Make a shortcut** below.


## Getting past the security prompts (downloaded builds)

When a pre-built app is downloaded from the internet, Windows and macOS show a caution because the app is not yet code-signed under a paid publisher certificate. The app is safe; these are the exact clicks to run it anyway. (You will **not** see these when running with the `dotnet run` command above — only when double-clicking a downloaded, pre-built app.)


### Windows — “Windows protected your PC” (SmartScreen)

1. Double-click the app. A blue box titled **“Windows protected your PC”** appears.
2. Click the small **More info** link in that box.
3. A **Run anyway** button appears at the bottom. Click it. The app starts, and Windows remembers your choice for next time.


### macOS — “unidentified developer” (Gatekeeper)

1. Double-click the app. macOS says it “cannot be opened because it is from an unidentified developer.” Click **OK** / **Done**.
2. Open the Apple menu → **System Settings → Privacy & Security**. Scroll down to the **Security** section.
3. You will see a line naming the app that was blocked. Click **Open Anyway**, then confirm with **Open** and your password.
4. The app opens, and macOS remembers your choice from then on.

> **WHY THIS HAPPENS** — Code-signing (Windows) and notarization (macOS) remove these prompts, and signed builds are the planned primary path for future releases. Until then, the steps above are the normal, safe way to run a downloaded build.


## Make a shortcut (skip the command next time)

You can save a tiny launcher so starting the app is a double-click:

| System | Make a double-click launcher |
| --- | --- |
| **Windows** | In the project folder, right-click → **New → Text Document**. Put one line in it: **`dotnet run --project ExercisePlanner.UI`** . Save it, then rename it from **.txt** to **`Start HSEEP Planner.bat`** . Double-click that file to launch. Right-click it → **Send to → Desktop (create shortcut)** for a desktop icon. |
| **macOS / Linux** | In the folder, create a file **`start.command`** (macOS) or **`start.sh`** (Linux) containing two lines — **`cd "$(dirname "$0")"`** and **`dotnet run --project ExercisePlanner.UI`** — then make it runnable once with **`chmod +x start.command`** (or `start.sh`). Double-click it to launch. |


## Troubleshooting

| Symptom | What to do |
| --- | --- |
| **“Couldn't find a project to run”** or a path error | The terminal is not in the app folder. Make sure you opened the terminal *inside* the project folder (see the first table), then run the command again. |
| **`dotnet` is not recognized** | The .NET runtime is not installed or the terminal is stale. Revisit Chapter 2, then open a fresh terminal. |
| First run seems stuck | The first build genuinely takes a minute or two and prints progress lines. Give it time; the window opens when it finishes. |
| The window opens but says the **template library was not found** | The **templates/hseep-2020** folder is missing or was separated from the app. See Chapter 3 — keep the whole project folder together. You can still author and save; you just cannot generate documents until the templates are back. |
| Closing the terminal closed the app | That is expected when running with `dotnet run`. Keep the terminal open, or use a shortcut/launcher as above. |


# 5. First Run & Your Files

*What you see the first time, and where your exercises and settings are kept.*

> **IN A NUTSHELL** — The app opens on the **Basics** step with a row of buttons across the top — **New**, **New from example**, **Open**, **Save**, **Save As**. Click **New from example** to see a complete, filled-in exercise. Your work saves as **.hseep** files wherever you choose. To back up, copy those files.


## The first screen

When the window opens you see three things: a **toolbar** across the top, a **list of steps** down the left, and the current step's form filling the rest. The app starts on **Basics**, the first step.

| Top button | What it does |
| --- | --- |
| **New** | Starts a fresh, empty exercise. |
| **New from example** | Loads a complete, worked example so you can see how a finished exercise fits together before building your own. |
| **Open…** | Opens an exercise you saved earlier (a **.hseep** file). |
| **Save** / **Save As…** | Saves the current exercise. The first save asks where to put the file and what to name it. |

> **START HERE** — For your very first look, click **New from example**. Then click through the steps on the left — Basics, Objectives, and so on — to see a real exercise. The **User Manual** walks through every step in detail.


## The one-minute check that everything works

1. Click **New from example** in the toolbar. The steps fill with the sample “Cascading Outage 2026” exercise.
2. Click the **Generate** step at the bottom of the step list.
3. You should see a list of documents this exercise needs, and (if the templates are in place) a **Choose folder & generate…** button that is clickable. If the button is greyed out with a note about the template library, revisit Chapter 3.
4. Click **Choose folder & generate…**, pick any folder, and confirm. The status line reports how many documents were written. Open that folder to see the generated Word and Excel files.

If that worked, your installation is complete and healthy.


## Where your files live

| File / data | Where it is | What it is |
| --- | --- | --- |
| Your **exercises** | Wherever you save them (you pick the folder). Each is one **.hseep** file. | The whole exercise in one file — safe to copy, email, or back up. |
| Generated **documents** | The folder you choose on the Generate step. | The Word (.docx) and Excel (.xlsx) documents, ready to use. |
| Your **people library** | On Windows: **%APPDATA%\HSEEP Exercise Planner\people-library.json**. On macOS/Linux: the matching user-config folder. | The reusable roster of people you save to reuse across exercises. |
| The **FEMA templates** | Inside the app's **templates/hseep-2020** folder. | FEMA's official templates the app fills in. Ships with the app. |

> **PRIVATE BY DESIGN** — Everything above is on **your** computer. The app has no account and no cloud, and never sends your exercises anywhere. What you back up is entirely in your hands.


## Backing up

Because everything is ordinary files, backing up is simple:

- **Your exercises:** copy your **.hseep** files to a backup drive, network share, or cloud folder — the same way you back up any document.
- **Your people library:** copy the **people-library.json** file (path in the table above) if you want to preserve or move your saved roster.
- **The app and templates:** keep a copy of the original project folder; you can always re-extract it from the ZIP.

> **A GOOD HABIT** — Keep each exercise's **.hseep** file and its generated documents in one clearly named folder per exercise (for example **Cascading Outage 2026**). Then a single folder copy backs up everything for that exercise.


# 6. Troubleshooting & Keeping It Running

*Every common snag with its exact fix, plus updating and removing the app.*

> **IN A NUTSHELL** — Almost every install problem is one of three things: the terminal was not in the app folder, .NET is not the right version, or the templates folder got separated from the app. The table below names the fix for each.


## Symptom → fix

| Symptom | Fix |
| --- | --- |
| **`dotnet` is not recognized / command not found** | The .NET runtime is not installed, or the terminal was open before you installed it. Do Chapter 2, then open a **fresh** terminal and try again. |
| Version check shows **8 or 9**, not 10 | Install the .NET **10** SDK (Chapter 2). Multiple versions can coexist; the app selects 10 on its own. |
| **“Couldn't find a project to run”** | The terminal is not inside the app folder. Reopen a terminal *in* the project folder (Chapter 4, first table) and run the command again. |
| First run takes a long time | Normal — the first build compiles the app and can take a minute or two, with progress lines. It is quick every time after. |
| **“Windows protected your PC”** on a downloaded build | Click **More info → Run anyway** (Chapter 4). This is the expected prompt for an unsigned download. |
| macOS **“unidentified developer”** | System Settings → **Privacy & Security → Open Anyway** (Chapter 4). |
| Window opens but **Generate** is greyed out / “template library not found” | The **templates/hseep-2020** folder is missing or was separated from the app. Restore the whole project folder (Chapter 3). You can still author and save meanwhile. |
| Closing the terminal closed the app | Expected with `dotnet run`. Keep the terminal open, or make a double-click launcher (Chapter 4). |
| Generated documents still show **[bracketed]** text | That is by design — anything you have not filled in keeps FEMA's own prompt so the document stays a usable draft. Fill those fields and regenerate. (See the User Manual.) |
| The app will not start and prints an error you do not recognize | Copy the full error text. Confirm .NET 10 (Chapter 2) and that the whole project folder is intact (Chapter 3). Most start-up errors are one of those two. |


## Updating to a newer version

Updating is just replacing the app folder with a newer one — your saved exercises are separate files and are never touched:

1. Save and close any open exercise.
2. Get the newer version the same way you did in Chapter 3 (download the new ZIP, or **`git pull`** if you cloned it).
3. If you downloaded a fresh ZIP, unzip it to a new folder and start the app from there (Chapter 4). Your **.hseep** files and your people library are untouched — just open your exercises as usual.
4. Once you are happy with the new version, you can delete the old app folder.

> **YOUR WORK IS SAFE** — Your exercises live in **.hseep** files you chose the location for, and your people library lives in your user-config folder — neither is inside the app folder, so replacing the app never affects them.


## Removing the app

1. Delete the **project folder** — that removes the app and the bundled templates.
2. Optionally delete your **people library** at **%APPDATA%\HSEEP Exercise Planner** (Windows) or the matching user-config folder (macOS/Linux) if you no longer want your saved roster.
3. Your **.hseep** exercise files and any generated documents remain wherever you saved them; delete those separately if you want them gone.
4. .NET can stay — it is a shared Microsoft component other apps may use. Remove it from **Add or Remove Programs** (Windows) only if nothing else needs it.

> **NEED MORE?** — For how to *use* the app once it is running, see the **User Manual**. For how it works under the hood, see the **Programming Guide**.
