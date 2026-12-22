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
using GalacticShrine.Enumeration.Compression;
using static GalacticShrine.Enumeration.Compression.Algorithmes;
using GalacticShrine.Interface;

namespace GalacticShrine.Outils.Compression {

	/**
	 * <summary>
	 *   [FR] Fournisseur «sans compression».  
	 *   [EN] “No compression” provider.
	 * </summary>
	 **/
	internal sealed class AucunProvider: CompressionInterface {

		/** 
		 * <summary>
		 *   [FR] Identifiant du mode de compression.  
		 *   [EN] Compression mode identifier.
		 * </summary>
		 **/
		public byte Id => (byte)Aucun;

		/** 
		 * <summary>
		 *   [FR] Type logique de compression.  
		 *   [EN] Logical compression type.
		 * </summary>
		 **/
		public Algorithmes Type => Aucun;

		/** 
		 * <summary>
		 *   [FR] Nom convivial du fournisseur.  
		 *   [EN] Human-readable provider name.
		 * </summary>
		 **/
		public string Nom => "Aucun";

		/** 
		 * <summary>
		 *   [FR] Compresse un bloc mémoire (retourne les données telles quelles).  
		 *   [EN] Compresses a memory block (returns the data as-is).
		 * </summary>
		 **/
		public byte[] Compresser(ReadOnlySpan<byte> Donnees) => Donnees.ToArray();

		/** 
		 * <summary>
		 *   [FR] Décompresse un bloc mémoire (retourne les données telles quelles).  
		 *   [EN] Decompresses a memory block (returns the data as-is).
		 * </summary>
		 **/
		public byte[] Decompression(ReadOnlySpan<byte> Donnees, long TailleOriginale) => Donnees.ToArray();
	}
}
