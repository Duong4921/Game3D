#pragma warning disable 0618
using System;


public class TextureDoesNotExistsException:Exception
{
	public string texturePath;
	public TextureDoesNotExistsException (string path)
	{
		texturePath=path;
	}
}



