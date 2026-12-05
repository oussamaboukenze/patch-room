# Modèles du quartier

Les emplacements facultatifs se trouvent dans `Assets/_Project/Resources/StreetModels/`. Unity accepte un prefab contenant un modèle FBX et ses matériaux URP/Lit. Chaque prefab est purement visuel, sans script, Rigidbody, caméra ou lumière. Les collisions et le mouvement viennent des objets existants.

| Prefab | Pivot, dimensions et orientation |
| --- | --- |
| Sedan.prefab | Pivot au sol, au centre. Nez vers +X. Environ 4,2 m × 1,76 m, hauteur 1,45 m. |
| Taxi.prefab | Même repère que Sedan, avec son enseigne et sa livrée. |
| UpperFacade.prefab | Pivot au milieu du bord inférieur. Face visible vers +Z. Module normalisé à 1 m de large et 1 m de haut, étiré aux dimensions des étages. Les portes et vitrines restent au rez-de-chaussée. |

Pour un véhicule plus détaillé, prévoir plusieurs maillages dans un LODGroup sur le prefab. Les jantes et les vitrages peuvent partager leurs matériaux entre véhicules.
