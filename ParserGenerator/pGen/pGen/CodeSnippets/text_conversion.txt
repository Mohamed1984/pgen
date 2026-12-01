export module text_conversion;

import std;

using namespace std;

export namespace text_conversion {

	enum UTFEncoding {
		UTF8, UTF16LE, UTF16BE, UTF32LE, UTF32BE
	};

	template<std::ranges::input_range InRng, UTFEncoding Encoding = UTF8>
		requires std::is_same_v<char, std::ranges::range_value_t<InRng>>
	class text_reader final //: virtual public ITextReader
	{
	public:
		using InIterator = std::ranges::iterator_t<InRng>;

		text_reader(InRng& inRng)
			:in_rng(inRng)
		{
		}

		const static inline uint32_t bom_word = 0xfeff;

		/*int Read(char32_t* buffer, int count)
		{
			auto it = begin();
			int i;
			for (i = 0; i < count && it!=end(); i++)
			{
				buffer[i] = *it++;
			}
			return i;
		}*/

		u32string ReadToEnd()
		{
			return *this | std::ranges::to<std::u32string>();
		}
		/*{
			u32string outStr{};

			const int BUF_SIZE = 64;

			char32_t buf[BUF_SIZE];

			int readChars = 0;

			while ((readChars = Read(buf, BUF_SIZE)) == BUF_SIZE)
			{
				outStr.append(buf, buf + BUF_SIZE);
			}
			outStr.append(buf, buf + readChars);
			return outStr;
		}*/


		//int Read(char32_t* buffer, int count)
		//{
		//	if (count <= 0)
		//		return 0;

		//	if (bytesRead == 0)//this is not BOM
		//	{
		//		uint32_t ch = read_char();

		//		if (ch == 0xffffffff)//nothing to read
		//			return 0;
		//		if (ch != bom_word)
		//		{
		//			buffer[0] = ch;
		//			return internal_read(buffer + 1, count - 1) + 1;
		//		}
		//	}
		//	return internal_read(buffer, count);
		//}
		//int internal_read(char32_t* buffer, int count)
		//{
		//	int i;
		//	for (i = 0; i < count; i++)
		//	{
		//		uint32_t ch = read_char();
		//		if (ch == 0xffffffff)
		//			break;
		//		buffer[i] = (char32_t)ch;
		//	}
		//	return i;
		//}

		class iterator {
		public:
			using difference_type = std::ptrdiff_t;
			using value_type = char32_t;
			iterator() :_reader(nullptr) {}

			iterator(const text_reader<InRng, Encoding>& reader, const InIterator& input_it)
				:_reader(&reader)
			{
				_iit = input_it;
				ch = _reader->read_char(_iit);

				if (ch == bom_word)
					ch = _reader->read_char(_iit);
			}

			char32_t operator * () const
			{
				return ch;
			}

			iterator& operator++()
			{
				ch = _reader->read_char(_iit);
				return *this;
			}

			iterator operator++(int)
			{
				auto current_it = *this;
				ch = _reader->read_char(_iit);
				return current_it;
			}

			bool operator==(const iterator& other_it)const
				requires std::forward_iterator<InIterator>
			{
				return _reader == other_it._reader && _iit == other_it._iit;
			}

			bool operator==(const std::default_sentinel_t& other_it)const
			{
				return ch == 0xffffffff;
			}

			auto get_input_iterator()
			{
				return _iit;
			}
			//int get_read_bytes()
			//{
			//	return bytes_read;
			//}
		private:
			char32_t ch;
			const text_reader<InRng, Encoding>* _reader;
			InIterator _iit;
			//size_t bytes_read = 0;
		};

		iterator begin() const
		{
			return iterator{ *this, in_rng.begin() };
		}

		std::default_sentinel_t end() const
		{
			return default_sentinel_t{};
		}

	protected:

		InRng& in_rng;
		//int bytesRead = 0;
	private:
		/// <summary>
		/// tries to read one character from the input range
		/// </summary>
		/// <typeparam name="CharType"></typeparam>
		/// <returns>0xffffffff if fail, otherwise char value</returns>
		inline uint32_t read_char(InIterator& input_it) const
		{
			if (Encoding == UTF32LE || Encoding == UTF32BE)
				return read_utf32_char(input_it);
			else if (Encoding == UTF16LE || Encoding == UTF16BE)
				return read_utf16_char(input_it);
			else if (Encoding == UTF8)
				return read_utf8_char(input_it);
		}


		inline uint32_t read_utf32_char(InIterator& input_it) const
		{
			uint8_t readBuff[4];

			if (readBytes(readBuff, 4, input_it) < 4)
				return 0xffffffff;

			uint32_t charValue = 0;

			if (Encoding == UTF32BE)
			{
				charValue = (readBuff[0] << 24)
					| (readBuff[1] << 16)
					| (readBuff[2] << 8)
					| readBuff[3];
			}
			else
			{
				charValue = (readBuff[3] << 24)
					| (readBuff[2] << 16)
					| (readBuff[1] << 8)
					| readBuff[0];
			}
			return charValue;
		}

		inline uint32_t read_utf16_char(InIterator& input_it) const
		{
			uint8_t readBuff[2];

			if (readBytes(readBuff, 2, input_it) < 2)
				return 0xffffffff;

			uint32_t charValue;

			//read leading char
			uint16_t leading = 0;
			if (Encoding == UTF16BE)
				leading = (readBuff[0] << 8)
				| readBuff[1];
			else
				leading = (readBuff[1] << 8)
				| readBuff[0];

			bool isLeadingSurrogate = leading >= 0xd800 && leading <= 0xdbff;

			if (isLeadingSurrogate == false)
			{
				charValue = leading;
				return charValue;
			}

			if (readBytes(readBuff, 2, input_it) < 2)
				return 0xffffffff;

			//we should have a pair of surrogates!
			uint16_t trailing = 0;
			if (Encoding == UTF16BE)
				trailing = (readBuff[0] << 8)
				| readBuff[1];
			else
				trailing = (readBuff[1] << 8)
				| readBuff[0];

			bool isTrailingSurrogate = trailing >= 0xdc00 && trailing <= 0xdfff;

			if (isTrailingSurrogate == false)
				throw std::exception("Invalid surrogate pair");

			uint32_t x = (0x03ff & trailing)
				| ((0x3f & leading) << 10);
			uint16_t w = (0x03c0 & leading) >> 6;
			uint32_t u = w + 1;

			charValue = x | (u << 16);

			return charValue;
		}

		inline uint32_t read_utf8_char(InIterator& input_it) const
		{
			if (input_it == in_rng.end())
				return 0xffffffff;

			uint32_t charValue;

			uint8_t b0 = *input_it++;
			//input_it.bytes_read++;

			//read first byte
			charValue = b0;
			if ((b0 & 0x80) == 0)//single byte char
				return charValue;

			//it must be 2 or more byte char
			if (input_it == in_rng.end())
				return 0xffffffff;

			uint8_t b1 = *input_it++;
			//input_it.bytes_read++;

			charValue <<= 6;

			charValue |= (b1 & 0x3f);

			if ((b0 & 0xe0) == 0xc0)//2 byte only
			{
				charValue &= ~(0xfffff800);

				return charValue;
			}

			if (input_it == in_rng.end())
				return 0xffffffff;

			uint8_t b2 = *input_it++;
			//input_it.bytes_read++;

			charValue <<= 6;
			charValue |= (b2 & 0x3f);

			if ((b0 & 0xf0) == 0xe0)//3 byte only
			{
				charValue &= ~(0xffff0000);

				return charValue;
			}

			if (input_it == in_rng.end())
				return 0xffffffff;

			uint8_t b3 = *input_it++;
			//input_it.bytes_read++;

			charValue <<= 6;
			charValue |= (b3 & 0x3f);

			if ((b0 & 0xf8) == 0xf0)//4 byte char
			{
				charValue &= ~(0xffe00000);

				return charValue;
			}

			return charValue;
		}

		inline int readBytes(uint8_t* buff, int count, InIterator& input_it) const
		{
			int i = 0;
			for (i = 0; i < count; i++)
				if (input_it == in_rng.end())
					return i;
				else
				{
					buff[i] = *input_it++;
				}
			return i;
		}
	};



	//export class ITextWriter
	//{
	//public:
	//	virtual int Write(std::span<char32_t> str) = 0;
	//	virtual int Write(const char32_t* buffer, int count) = 0;
	//	virtual int GetWrittenByteCount() = 0;
	//};

	/// <summary>
	/// writes char32 sequence of characters into encoded UTF byte stream 
	/// </summary>
	template<typename OutRng, UTFEncoding Encoding = UTF8>
		requires std::ranges::output_range<OutRng, char>
	class text_writer final //:virtual public ITextWriter
	{
	public:

		text_writer(OutRng& outputRange, bool writeBOM = true)
			:outRng(outputRange)
		{
			_writeBOM = writeBOM;
		}


		const static inline uint32_t bom_word = 0xfeff;


		//int Write(std::span<char32_t> str) //override
		//{
		//	return Write(str.data(), str.size());
		//}
		/// <summary>
		/// Writes utf32 unicode characters to UTF32 encoding
		/// </summary>
		/// <param name="buffer"></param>
		/// <param name="count"></param>
		/// <returns>the actual written char32 count</returns>
		//int Write(const char32_t* buffer, int count) //override
		//{
		//	char writeBuff[4];

		//	int charsWritten = 0;

		//	//if at start of stream
		//	if (_writeBOM && _writtenBytes == 0)
		//	{
		//		char32_t ch = 0x0000feff;
		//		int byteCount = write_char(ch, writeBuff);
		//		for (int i = 0; i < byteCount; i++)
		//		{
		//			if (it == outRng.end())
		//				return charsWritten;
		//			else
		//				*it++ = writeBuff[i];
		//		}
		//		_writtenBytes += byteCount;
		//	}
		//	for (int i = 0; i < count; i++)
		//	{
		//		char32_t ch = buffer[i];
		//		int byteCount = write_char(ch, writeBuff);
		//		for (int i = 0; i < byteCount; i++)
		//		{
		//			if (it == outRng.end())
		//				return charsWritten;
		//			else
		//				*it++ = writeBuff[i];
		//		}
		//		_writtenBytes += byteCount;
		//		charsWritten++;
		//	}
		//	return charsWritten;
		//}

		/// <summary>
		/// The number of bytes written to the output stream since the object creation
		/// </summary>
		/// <returns></returns>
		int GetWrittenByteCount() //override
		{
			return _writtenBytes;
		}

		class iterator {
		public:
			using difference_type = std::ptrdiff_t;
			using value_type = char32_t;
			iterator() {}

			iterator(text_writer< OutRng, Encoding>& writer, const std::ranges::iterator_t<OutRng>& output_it)
				:_writer(&writer), _oit(output_it)
			{
				if (writer._writeBOM)
					write_char(0x0000feff);
			}

			iterator& operator*()
			{
				return *this;
			}

			iterator& operator++()
			{
				return *this;
			}

			iterator& operator++(int) {
				return *this;
			}

			char32_t operator=(char32_t ch)
			{
				write_char(ch);
				return ch;
			}

			bool operator==(const std::default_sentinel_t& sentinel)const
			{
				return end_reached;
			}

		private:

			void write_char(char32_t ch)
			{
				char writeBuff[4];
				int byteCount = _writer->write_char(ch, writeBuff);
				int i;
				for (i = 0; i < byteCount && _oit != _writer->outRng.end(); i++)
				{
					*_oit = writeBuff[i];
					++_oit;
					_writer->_writtenBytes++;
				}
				if (i < byteCount)
					end_reached = true;
			}
			bool end_reached = false;
			char32_t ch;
			text_writer<OutRng, Encoding>* _writer = nullptr;
			std::ranges::iterator_t<OutRng> _oit;
		};

		iterator begin()
		{
			return iterator{ *this,outRng.begin() };
		}

		std::default_sentinel_t end() const
		{
			return std::default_sentinel_t{};
		}


	protected:
		//std::ranges::iterator_t<OutRng> it;
		OutRng& outRng;
		bool _writeBOM = true;
		int _writtenBytes = 0;
	private:

		int write_char(char32_t ch, char* outBuffer)
		{
			if (Encoding == UTF32LE || Encoding == UTF32BE)
				return write_char_utf32(ch, outBuffer);
			else if (Encoding == UTF16LE || Encoding == UTF16BE)
				return write_char_utf16(ch, outBuffer);
			else if (Encoding == UTF8)
				return write_char_utf8(ch, outBuffer);
		}

		int write_char_utf32(char32_t ch, char* outBuffer)
		{
			uint32_t chValue = (uint32_t)ch;

			char chBytes[4] = { chValue & 0xff,
			(chValue & 0xff00) >> 8,
			(chValue & 0xff0000) >> 16,
			(chValue & 0xff000000) >> 24 };

			if (Encoding == UTF32BE)
				for (int j = 0; j < 4; j++)
					outBuffer[j] = chBytes[3 - j];
			else
				for (int j = 0; j < 4; j++)
					outBuffer[j] = chBytes[j];
			return 4;
		}

		int write_char_utf16(char32_t ch, char* outBuffer)
		{
			uint32_t chValue = (uint32_t)ch;

			if ((chValue & 0xffff0000) == 0)//simple case --> translate to one UTF16 character
			{
				uint16_t ch16Value = (uint16_t)chValue;

				return write_char_utf16_half((char16_t)ch16Value, outBuffer);
			}
			else//a surrogate 
			{
				uint16_t x = chValue & 0xffff;
				uint16_t u = (chValue & 0x1f0000) >> 16;
				uint16_t w = u - 1;

				uint32_t lowChar = 0xdc00 | (x & 0x03ff);

				uint32_t highChar = 0xd800 | ((x & 0xfc00) >> 10) | ((w & 0xf) << 6);

				int retChars = 0;
				retChars = write_char_utf16_half((char16_t)highChar, outBuffer);
				retChars += write_char_utf16_half((char16_t)lowChar, outBuffer + 2);
				return retChars;
			}
		}

		int write_char_utf8(char32_t ch, char* outBuffer)
		{
			uint32_t chValue = (uint32_t)ch;

			if ((chValue & 0xffffff80) == 0)//one byte only
			{
				outBuffer[0] = (char)(chValue & 0xff);
				return 1;
			}
			else if ((chValue & 0xfffff800) == 0)//two bytes
			{
				uint16_t x = chValue & 0x3f;
				uint16_t y = (chValue & 0x7c0) >> 6;
				char first = y | 0xc0;
				char second = x | 0x80;
				outBuffer[0] = first;
				outBuffer[1] = second;
				return 2;
			}
			else if ((chValue & 0xffff0000) == 0)//three bytes
			{
				uint16_t x = chValue & 0x3f;
				uint16_t y = (chValue & 0xfc0) >> 6;
				uint16_t z = (chValue & 0xf000) >> 12;
				char first = 0xe0 | z;
				char second = 0x80 | y;
				char third = 0x80 | x;
				outBuffer[0] = first;
				outBuffer[1] = second;
				outBuffer[2] = third;
				return 3;
			}
			else
			{
				uint16_t x = chValue & 0x3f;
				uint16_t y = (chValue & 0xfc0) >> 6;
				uint16_t z = (chValue & 0xf000) >> 12;
				uint16_t u = (chValue & 0x1f0000) >> 16;
				char first = 0xf0 | ((u & 0x1c) >> 2);
				char second = 0x80 | ((u & 0x3) << 4) | z;
				char third = 0x80 | y;
				char fourth = 0x80 | x;
				outBuffer[0] = first;
				outBuffer[1] = second;
				outBuffer[2] = third;
				outBuffer[3] = fourth;
				return 4;
			}
		}

		int write_char_utf16_half(char16_t ch, char* outBuffer)
		{
			uint16_t ch16Value = (uint16_t)ch;

			char charBytes[2] = { ch16Value & 0xff,
			(ch16Value & 0xff00) >> 8 };

			if (Encoding == UTF16BE)
			{
				outBuffer[0] = charBytes[1];
				outBuffer[1] = charBytes[0];
			}
			else {
				outBuffer[0] = charBytes[0];
				outBuffer[1] = charBytes[1];
			}
			return 2;
		}
	};

	u32string u8_to_u32(string srcString)
	{
		text_reader<string> reader{ srcString };

		return reader | std::ranges::to<std::u32string>();
	}

	string u32_to_u8(u32string srcString)
	{
		std::ostringstream s;

		auto rng = std::ranges::subrange(std::ostreambuf_iterator<char>{ s }, std::unreachable_sentinel);

		text_writer<decltype(rng)> writer{ rng ,false };

		std::copy(srcString.begin(), srcString.end(), writer.begin());

		return s.str();
	}


	auto to_range(std::ifstream& stream)
	{
		std::istreambuf_iterator<char> b{ stream };

		std::istreambuf_iterator<char> e;

		return std::ranges::subrange(b, e);
	}

	auto to_range(std::ofstream& stream)
	{
		std::ostreambuf_iterator<char> b{ stream };

		return std::ranges::subrange(b, std::unreachable_sentinel);
	}

	class utf8_to_utf16_encoder
	{
	public:
		utf8_to_utf16_encoder(istream& in)
			:_inputStream(in)
		{
		}

		int Read(char16_t* outBuff, int count)
		{
			int outIndex = 0;

			while (outIndex < count)
			{
				int remBufferChars = outBufferSize - outBufferIndex;
				int desiredCharCount = count - outIndex;
				int copyCount = desiredCharCount < remBufferChars ? desiredCharCount : remBufferChars;

				for (int i = 0; i < copyCount; i++)
					outBuff[outIndex++] = outBuffer[outBufferIndex++];
				if (desiredCharCount > remBufferChars)//we already consumed all buffer data
				{
					if (_inputStream.eof() == false)
						reloadOutBuffer();
					else
						break;
				}
			}
			return outIndex;
		}

	protected:
		//Fill outBuffer
		void reloadOutBuffer()
		{
			int index = 0;
			while (index < BuffLen - 1)//while there are two places at least empty
			{
				char b0;
				char b1;
				char b2;
				char b3;



				bool isStartStream = startStream;
				startStream = false;

				_inputStream.get(b0);

				if (_inputStream.eof())
					break;

				if ((b0 & 0x80) == 0)
				{
					outBuffer[index] = b0;
					index++;
					continue;
				}



				_inputStream.get(b1);
				if (_inputStream.eof())
					break;


				if ((b0 & 0xe0) == 0xc0 && (b1 & 0xc0) == 0x80)
				{
					outBuffer[index] = ((b0 & 0x1f) << 6) | (b1 & 0x3f);
					index++;
					continue;
				}



				_inputStream.get(b2);

				if (_inputStream.eof())
					break;

				if ((b0 & 0xf0) == 0xe0 && (b1 & 0xc0) == 0x80 && (b2 & 0xc0) == 0x80)
				{

					outBuffer[index] = ((b0 & 0x0f) << 12) | ((b1 & 0x3f) << 6) | (b2 & 0x3f);

					if (!(index == 0 && isStartStream == true && outBuffer[index] == 0xfeff))//if not the bom
						index++;
					continue;
				}

				_inputStream.get(b3);

				if (_inputStream.eof())
					break;

				//this may be more than 16 bits !
				if ((b0 & 0xf8) == 0xf0 && (b1 & 0xc0) == 0x80 && (b2 & 0xc0) == 0x80 && (b3 & 0xc0) == 0x80)
				{
					uint32_t ch = ((b0 & 0x07) << 18)
						| ((b1 & 0x3f) << 12)
						| ((b2 & 0x3f) << 6)
						| (b3 & 0x3f);
					uint32_t low = ch & 0xffff;
					uint32_t high = (ch & 0xffff0000) >> 16;
					high = high - 1;

					uint32_t shigh = 0xd800 | (high << 6) | (low >> 10);
					uint32_t slow = 0xdc00 | (low & 0x3ff);
					outBuffer[index] = shigh;
					outBuffer[index + 1] = slow;
					index += 2;
					continue;
				}
			}
			//startStream = false;
			outBufferSize = index;
			outBufferIndex = 0;
		}
		istream& _inputStream;
		static const inline int BuffLen = 64;
		char16_t outBuffer[BuffLen];
		int outBufferSize = 0;
		int outBufferIndex = 0;
		bool startStream = true;
	};
}
