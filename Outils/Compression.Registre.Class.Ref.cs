/**
 * Copyright © 2023-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2023-2026, Galactic-Shrine - Tous droits réservés.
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
using System.Collections.Generic;
using GalacticShrine.Enumeration.Compression;
using static GalacticShrine.Enumeration.Compression.Algorithmes;
using GalacticShrine.Exceptions;
using GalacticShrine.Outils.Compression;
using GalacticShrine.Interface;

namespace GalacticShrine.Outils {

	/**
   * <summary>
   *   [FR] Registre interne des fournisseurs de compression.  
   *   [EN] Internal registry of compression providers.
   * </summary>
   **/
	public static class CompressionRegistre {

		/** 
		 * <summary>
		 *   [FR] Dictionnaire des fournisseurs par type de compression.  
		 *   [EN] Dictionary of providers by compression type.
		 * </summary>
		 **/
		private static readonly Dictionary<Algorithmes, CompressionInterface> _ParType = new() {
			{ Aucun,   new AucunProvider()   },
			{ GZip,    new GZipProvider()    },
			{ Deflate, new DeflateProvider() },
			{ Brotli,  new BrotliProvider()  },
		};

		/**
		 * <summary>
		 *   [FR] Indique si un algorithme de compression possède un fournisseur enregistré.  
		 *   [EN] Indicates whether a compression algorithm has a registered provider.
		 * </summary>
		 * <param name="Mode">
		 *   [FR] Algorithme de compression à vérifier.
		 *   [EN] Compression algorithm to check.
		 * </param>
		 **/
		public static bool EstSupporte(Algorithmes Mode) => _ParType.ContainsKey(Mode);

		/**
		 * <summary>
		 *   [FR] Indique si un identifiant binaire possède un fournisseur enregistré.  
		 *   [EN] Indicates whether a binary identifier has a registered provider.
		 * </summary>
		 * <param name="Id">
		 *   [FR] Identifiant binaire à vérifier.
		 *   [EN] Binary identifier to check.
		 * </param>
		 **/
		public static bool EstIdentifiantSupporte(byte Id) => EstSupporte((Algorithmes)Id);

		/** 
		 * <summary>
		 *   [FR] Obtient un fournisseur de compression par type.  
		 *   [EN] Gets a compression provider by type.
		 * </summary>
		 * <param name="Mode">
		 *	 [FR] Type de compression souhaité.
		 *	 [EN] Desired compression type.
		 * </param>
		 **/
		public static CompressionInterface Obtenir(Algorithmes Mode) {

			if(!_ParType.TryGetValue(Mode, out CompressionInterface Provider))
				throw new GsNonSupportesException($"Algorithme de compression non supporté : {Mode} ({(byte)Mode}). / Unsupported compression algorithm: {Mode} ({(byte)Mode}).");

			return Provider;
		}

		/** 
		 * <summary>
		 *   [FR] Obtient un fournisseur de compression par identifiant binaire.  
		 *   [EN] Gets a compression provider by binary identifier.
		 * </summary>
		 * <param name="Id">
		 *	 [FR] Identifiant binaire du fournisseur.
		 *	 [EN] Binary identifier of the provider.
		 * </param>
		 **/
		public static CompressionInterface DepuisId(byte Id) => Obtenir((Algorithmes)Id);
	}
}
