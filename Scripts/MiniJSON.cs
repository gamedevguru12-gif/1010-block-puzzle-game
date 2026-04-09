// ============================================================
//  MiniJSON.cs
//  Part of: 1010! Block Puzzle Game
//
//  ⚠️  DEMO STUB — Full source code available for purchase.
//  📩  Contact: contact@yourdomain.com
//  🌐  More games: https://yourdomain.com
// ============================================================


// SourcesPostProcessor 
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace XUPorterJSON
{
	public class MiniJSON
	{
		public static object jsonDecode(string json)
    // 🔒 Method body removed in demo version.
//    Purchase the full source code to access complete implementation.
//    → https://yourdomain.com/buy

		}

		public static string jsonEncode(object json)
    // 🔒 Method body removed in demo version.
//    Purchase the full source code to access complete implementation.
//    → https://yourdomain.com/buy

		}

		public static bool lastDecodeSuccessful()
    // 🔒 Method body removed in demo version.
//    Purchase the full source code to access complete implementation.
//    → https://yourdomain.com/buy

		}

		public static int getLastErrorIndex()
    // 🔒 Method body removed in demo version.
//    Purchase the full source code to access complete implementation.
//    → https://yourdomain.com/buy

		}

		public static string getLastErrorSnippet()
    // 🔒 Method body removed in demo version.
//    Purchase the full source code to access complete implementation.
//    → https://yourdomain.com/buy

		}

		protected static Hashtable parseObject(char[] json, ref int index)
    // 🔒 Method body removed in demo version.
//    Purchase the full source code to access complete implementation.
//    → https://yourdomain.com/buy

		}

		protected static ArrayList parseArray(char[] json, ref int index)
    // 🔒 Method body removed in demo version.
//    Purchase the full source code to access complete implementation.
//    → https://yourdomain.com/buy

		}

		protected static object parseValue(char[] json, ref int index, ref bool success)
    // 🔒 Method body removed in demo version.
//    Purchase the full source code to access complete implementation.
//    → https://yourdomain.com/buy

		}

		protected static string parseString(char[] json, ref int index)
    // 🔒 Method body removed in demo version.
//    Purchase the full source code to access complete implementation.
//    → https://yourdomain.com/buy

		}

		protected static double parseNumber(char[] json, ref int index)
    // 🔒 Method body removed in demo version.
//    Purchase the full source code to access complete implementation.
//    → https://yourdomain.com/buy

		}

		protected static int getLastIndexOfNumber(char[] json, int index)
    // 🔒 Method body removed in demo version.
//    Purchase the full source code to access complete implementation.
//    → https://yourdomain.com/buy

		}

		protected static void eatWhitespace(char[] json, ref int index)
    // 🔒 Method body removed in demo version.
//    Purchase the full source code to access complete implementation.
//    → https://yourdomain.com/buy

		}

		protected static int lookAhead(char[] json, int index)
    // 🔒 Method body removed in demo version.
//    Purchase the full source code to access complete implementation.
//    → https://yourdomain.com/buy

		}

		protected static int nextToken(char[] json, ref int index)
    // 🔒 Method body removed in demo version.
//    Purchase the full source code to access complete implementation.
//    → https://yourdomain.com/buy

		}

		protected static bool serializeObjectOrArray(object objectOrArray, StringBuilder builder)
    // 🔒 Method body removed in demo version.
//    Purchase the full source code to access complete implementation.
//    → https://yourdomain.com/buy

		}

		protected static bool serializeObject(Hashtable anObject, StringBuilder builder)
    // 🔒 Method body removed in demo version.
//    Purchase the full source code to access complete implementation.
//    → https://yourdomain.com/buy

		}

		protected static bool serializeDictionary(Dictionary<string, string> dict, StringBuilder builder)
    // 🔒 Method body removed in demo version.
//    Purchase the full source code to access complete implementation.
//    → https://yourdomain.com/buy

		}

		protected static bool serializeArray(ArrayList anArray, StringBuilder builder)
    // 🔒 Method body removed in demo version.
//    Purchase the full source code to access complete implementation.
//    → https://yourdomain.com/buy

		}

		protected static bool serializeValue(object value, StringBuilder builder)
    // 🔒 Method body removed in demo version.
//    Purchase the full source code to access complete implementation.
//    → https://yourdomain.com/buy

		}

		protected static void serializeString(string aString, StringBuilder builder)
    // 🔒 Method body removed in demo version.
//    Purchase the full source code to access complete implementation.
//    → https://yourdomain.com/buy

		}

		protected static void serializeNumber(double number, StringBuilder builder)
    // 🔒 Method body removed in demo version.
//    Purchase the full source code to access complete implementation.
//    → https://yourdomain.com/buy

		}

		private const int TOKEN_NONE = 0;

		private const int TOKEN_CURLY_OPEN = 1;

		private const int TOKEN_CURLY_CLOSE = 2;

		private const int TOKEN_SQUARED_OPEN = 3;

		private const int TOKEN_SQUARED_CLOSE = 4;

		private const int TOKEN_COLON = 5;

		private const int TOKEN_COMMA = 6;

		private const int TOKEN_STRING = 7;

		private const int TOKEN_NUMBER = 8;

		private const int TOKEN_TRUE = 9;

		private const int TOKEN_FALSE = 10;

		private const int TOKEN_NULL = 11;

		private const int BUILDER_CAPACITY = 2000;

		protected static int lastErrorIndex = -1;

		protected static string lastDecode = string.Empty;
	}
}