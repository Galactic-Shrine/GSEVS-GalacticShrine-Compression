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

namespace GalacticShrine.Interface {

	/**
	 * <summary>
	 *   [FR] Interface d’abstraction d’un fournisseur de compression.  
	 *   [EN] Compression provider abstraction interface.
	 * </summary>
	 **/
	public interface CompressionInterface {

		/**
		 * <summary>
		 *   [FR] Identifiant binaire écrit dans l’index (doit rester stable).  
		 *   [EN] Binary identifier written in the index (must remain stable).
		 * </summary>
		 **/
		byte Id { get; }

		/**
		 * <summary>
		 *   [FR] Type logique de compression.  
		 *   [EN] Logical compression type.
		 * </summary>
		 **/
		Algorithmes Type { get; }

		/**
     * <summary>
     *   [FR] Nom convivial du fournisseur.  
     *   [EN] Human-readable provider name.
     * </summary>
     **/
		string Nom { get; }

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
		byte[] Compresser(ReadOnlySpan<byte> Donnees);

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
		 *	 [FR] Taille originale des données avant compression.
		 *	 [EN] Original size of the data before compression.
		 * </param>
		 **/
		byte[] Decompression(ReadOnlySpan<byte> Donnees, long TailleOriginale);
	}
}
