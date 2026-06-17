# README

A small C# security utility library focused on educational cryptography and steganography techniques.

## Overview

The project is organized around two main areas: **Cryptography** and **Steganography**. The code uses interfaces to keep algorithms interchangeable and composable.

## Features

### Cryptography

- Strategy-based encryption interface via `IEncryptionStrategy`
- Composable encryption pipeline through `CipherMachine`
- Multiple classic cipher implementations, including:
  - Atbash
  - Autokey
  - Beaufort
  - Caesar
  - Gronsfeld
  - Plaintext passthrough
  - Rail Fence
  - Reverse
  - Scytale
  - Simple XOR
  - Vigenere
  - Variant Beaufort
- Character utility methods for alphabet indexing and letter shifting
- Case-preserving letter transformations where applicable
- Non-letter characters preserved by several text-based ciphers

### Steganography

- `ISteganographyStrategy` interface for message encoding and decoding
- Least-significant-bit PNG steganography implementation
- Selectable color channels through a flagged `ColorChannel` enum
- UTF-8 message encoding
- End-of-message marker detection during decoding
- Input validation for file path, PNG format, selected channels, and message capacity

## Technical Highlights

- **Strategy Pattern**: Encryption and steganography algorithms are implemented behind small interfaces, making them easy to swap, combine, and extend.
- **Composable cipher pipeline**: `CipherMachine` applies encryption strategies in order and reverses that order for decryption.
- **Bit-level image manipulation**: `LeastSignificantBitPng` stores message bits inside the least significant bits of selected PNG color channels.
- **Utility-focused design**: Character extension methods centralize alphabet-related operations such as normalized indexing and Caesar-style shifting.
- **Clear algorithm separation**: Each cipher is implemented as its own class, making the repository easy to browse and reason about.

## Notes

- This project is intended as a programming showcase and learning-oriented implementation of security-related algorithms. It is **not** intended for production-grade cryptographic security.
- The steganography implementation includes Unity-specific image handling.

## License

This project is licensed under the PolyForm Noncommercial License 1.0.0.
