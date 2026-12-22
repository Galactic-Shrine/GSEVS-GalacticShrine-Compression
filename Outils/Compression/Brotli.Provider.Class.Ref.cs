/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 *
 * This Source Code Form is subject to the terms of the Mozilla Public License, v. 2.0.
 * If a copy of the MPL was not distributed with this file, You can obtain one at https://mozilla.org/MPL/2.0/.
 * Modifications to this file must be shared under the same Mozilla Public License, v. 2.0.
 *
 * Cette Forme de Code Source est soumise aux termes de la Licence Publique Mozilla, version 2.0.
 * Si une copie de la MPL ne vous a pas été distribuée avec ce fichier, vous pouvez en obtenir une à l'adresse suivante : https://mozilla.org/MPL/2.0/.
 * Les modifications apportées à ce fichier doivent être partagées sous la même Licence Publique Mozilla, v. 2.0.
 **/

using System;
using System.IO;
using System.IO.Compression;
using GalacticShrine.Enumeration.Compression;
using static GalacticShrine.Enumeration.Compression.Algorithmes;
using GalacticShrine.Interface;

namespace GalacticShrine.Outils.Compression {

	/**
   * <summary>
   *   [FR] Fournisseur de compression basé sur Brotli (BCL).  
   *        Identifiant de mode = 3.  
   *   [EN] Compression provider based on Brotli (BCL).  
   *        Mode identifier = 3.
   * </summary>
   **/
	internal sealed class BrotliProvider : CompressionInterface {

		/** 
		 * <summary>
		 *   [FR] Identifiant du mode de compression.  
		 *   [EN] Compression mode identifier.
		 * </summary>
		 **/
		public byte Id => (byte)Brotli;

		/** 
		 * <summary>
		 *   [FR] Type logique de compression.  
		 *   [EN] Logical compression type.
		 * </summary>
		 **/
		public Algorithmes Type => Brotli;

		/** 
		 * <summary>
		 *   [FR] Nom convivial du fournisseur.  
		 *   [EN] Human-readable provider name.
		 * </summary>
		 **/
		public string Nom => "Brotli";

		/** 
		 * <summary>
		 *   [FR] Compresse un bloc mémoire.  
		 *   [EN] Compresses a memory block.
		 * </summary>
		 * <param name="Donnees">
		 *	 [FR] Données à compresser.
		 *	 [EN] Data to compress.
		 * </param>
		 **/
		public byte[] Compresser(ReadOnlySpan<byte> Donnees) {

			using var ms = new MemoryStream();
			using(var br = new BrotliStream(ms, CompressionLevel.SmallestSize, leaveOpen: true)) {

				br.Write(Donnees);
			}

			return ms.ToArray();
		}

		/** 
		 * <summary>
		 *   [FR] Décompresse un bloc mémoire.  
		 *   [EN] Decompresses a memory block.
		 * </summary>
		 * <param name="Donnees">
		 *	 [FR] Données à décompresser.
		 *	 [EN] Data to decompress.
		 * </param>
		 * <param name="TailleOriginale">
		 *	 [FR] Taille originale des données (avant compression).
		 *	 [EN] Original size of the data (before compression).
		 * </param>
		 **/
		public byte[] Decompression(ReadOnlySpan<byte> Donnees, long TailleOriginale) {

			using var src = new MemoryStream(Donnees.ToArray());
			using var br = new BrotliStream(src, CompressionMode.Decompress);
			using var dst = new MemoryStream((int)Math.Min(TailleOriginale, int.MaxValue));

			br.CopyTo(dst);
			return dst.ToArray();
		}
	}
}
