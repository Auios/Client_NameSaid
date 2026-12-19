// Client_NameSaid: plays a sound when your name is said in chat, and shows it in blue.
//
// Plain TorqueScript on purpose. This used to be main.ts (compiled to main.lua) hooked in with
// BlockLua's bl.hook, but the BlockLua in modules/ (updated 2026-12-01) converts every hooked
// argument to a Lua value and back: an argument that starts with the tag byte becomes a
// netstring and comes back as a bare tag. A chat line arrives as "<tag><id> <text>", so its
// text was dropped and every chat message showed up empty. main.ts and main.lua are kept for
// reference and are not loaded.

if (!isObject(nameChatSound))
	new AudioProfile(nameChatSound)
	{
		fileName = "Add-Ons/Client_NameSaid/nameSound.wav";
		description = AudioGui;
		preload = true;
	};

// The letters and digits of %s, in order.
function nameSaid_alnum(%s)
{
	%keep = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
	%out = "";
	%n = strlen(%s);
	for (%i = 0; %i < %n; %i++)
	{
		%c = getSubStr(%s, %i, 1);
		if (strPos(%keep, %c) >= 0)
			%out = %out @ %c;
	}
	return %out;
}

// %msg with every match of %name, or of its letters and digits alone, in blue (ignoring case).
// "" when there is none.
function nameSaid_highlight(%msg, %name)
{
	%lower = strLwr(%msg);
	%full = strLwr(%name);
	%short = strLwr(nameSaid_alnum(%name));
	if (%short $= %full)
		%short = "";
	%fullLen = strlen(%full);
	%shortLen = strlen(%short);
	%len = strlen(%msg);
	%out = "";
	%last = 0;
	%i = 0;
	while (%i < %len)
	{
		%hit = 0;
		if (%fullLen && getSubStr(%lower, %i, %fullLen) $= %full)
			%hit = %fullLen;
		else if (%shortLen && getSubStr(%lower, %i, %shortLen) $= %short)
			%hit = %shortLen;
		if (%hit)
		{
			%out = %out @ getSubStr(%msg, %last, %i - %last) @ "<color:1589FF>" @ getSubStr(%msg, %i, %hit) @ "<color:ffffff>";
			%i += %hit;
			%last = %i;
		}
		else
			%i++;
	}
	if (%last == 0)
		return "";
	return %out @ getSubStr(%msg, %last, %len - %last);
}

package NameSaidChat
{
	// %line is the formatted chat line, "<tag><id> <text>"; %a4 is what the player typed, which
	// ends the text.
	function clientCmdChatMessage(%sender, %voice, %pitch, %line, %a1, %a2, %a3, %a4, %a5, %a6, %a7, %a8, %a9, %a10)
	{
		%name = $Pref::Player::NetName;
		if ($Pref::Client::nameSaidSound && %name !$= "" && %a4 !$= "")
		{
			%marked = nameSaid_highlight(%a4, %name);
			if (%marked !$= "")
			{
				alxPlay(nameChatSound);
				%text = detag(%line);
				%msgLen = strlen(%a4);
				%at = strlen(%text) - %msgLen;
				if (%at >= 0 && getSubStr(%text, %at, %msgLen) $= %a4)
					%line = getSubStr(%line, 0, strlen(%line) - %msgLen) @ %marked;
			}
		}
		return Parent::clientCmdChatMessage(%sender, %voice, %pitch, %line, %a1, %a2, %a3, %a4, %a5, %a6, %a7, %a8, %a9, %a10);
	}
};
activatePackage(NameSaidChat);
