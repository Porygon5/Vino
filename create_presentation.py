from docx import Document
from docx.shared import Pt, Inches, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.style import WD_STYLE_TYPE

# Créer un nouveau document
doc = Document()

# Configurer les marges
sections = doc.sections
for section in sections:
    section.top_margin = Inches(1)
    section.bottom_margin = Inches(1)
    section.left_margin = Inches(1)
    section.right_margin = Inches(1)

# PAGE DE GARDE
title = doc.add_heading('Rapport de présentation d'entreprise', 0)
title.alignment = WD_ALIGN_PARAGRAPH.CENTER

doc.add_paragraph()
p = doc.add_paragraph('Mathis VALLIER – DI24')
p.alignment = WD_ALIGN_PARAGRAPH.CENTER
p = doc.add_paragraph('Alternant Développeur Web')
p.alignment = WD_ALIGN_PARAGRAPH.CENTER

doc.add_paragraph()
doc.add_paragraph()

p = doc.add_paragraph('Tuteur entreprise : Aurélien POHU')
p.alignment = WD_ALIGN_PARAGRAPH.CENTER
p = doc.add_paragraph('Directeur des Systèmes d\'Information & Numérique')
p.alignment = WD_ALIGN_PARAGRAPH.CENTER

doc.add_paragraph()
doc.add_paragraph()
doc.add_paragraph()

# Logo TENUMERA (texte)
p = doc.add_paragraph('TENUMERA')
p.alignment = WD_ALIGN_PARAGRAPH.CENTER
run = p.runs[0]
run.font.size = Pt(24)
run.font.bold = True
run.font.color.rgb = RGBColor(0, 51, 153)

p = doc.add_paragraph('Services Numériques')
p.alignment = WD_ALIGN_PARAGRAPH.CENTER
run = p.runs[0]
run.font.size = Pt(14)
run.font.color.rgb = RGBColor(0, 51, 153)

doc.add_paragraph()
doc.add_paragraph()

p = doc.add_paragraph('14 rue Carrère, BP 90133')
p.alignment = WD_ALIGN_PARAGRAPH.CENTER
p = doc.add_paragraph('64001 Pau Cedex')
p.alignment = WD_ALIGN_PARAGRAPH.CENTER
p = doc.add_paragraph('www.tenumera.fr')
p.alignment = WD_ALIGN_PARAGRAPH.CENTER

doc.add_paragraph()
doc.add_paragraph()

# Logo CESI (texte)
p = doc.add_paragraph('CESI')
p.alignment = WD_ALIGN_PARAGRAPH.CENTER
run = p.runs[0]
run.font.size = Pt(20)
run.font.bold = True

p = doc.add_paragraph('ÉCOLE D\'INGÉNIEURS')
p.alignment = WD_ALIGN_PARAGRAPH.CENTER
run = p.runs[0]
run.font.size = Pt(12)

doc.add_page_break()

# TABLE DES MATIÈRES
doc.add_heading('Table des matières', 1)

toc_items = [
    ('Introduction', 3),
    ('1. Présentation de l\'entreprise', 3),
    ('   1.1 Cœur de métier', 3),
    ('   1.2 Historique', 3),
    ('   1.3 Activités et produits proposés', 4),
    ('   1.4 Implantation géographique', 5),
    ('   1.5 Clientèle', 5),
    ('   1.6 Organigramme général et du service', 6),
    ('2. Missions du service numérique', 6),
    ('   2.1 Missions pour le Groupe Terquem Généalogie', 6),
    ('   2.2 Missions pour la clientèle externe', 7),
    ('   2.3 Méthodologie de travail', 7),
    ('3. Mon rôle et mes missions pendant l\'alternance', 7),
    ('   3.1 Mon positionnement', 7),
    ('   3.2 Missions réalisées', 8),
    ('   3.3 Compétences techniques développées', 9),
    ('Conclusion', 10),
]

for item, page in toc_items:
    p = doc.add_paragraph(f'{item}{"." * (80 - len(item) - len(str(page)))} {page}')
    p.paragraph_format.left_indent = Inches(0.5) if item.startswith('   ') else Inches(0)

doc.add_page_break()

# INTRODUCTION
doc.add_heading('Introduction', 1)

intro_paragraphs = [
    "Dans le cadre de ma formation au CESI, j'effectue mon apprentissage professionnel au sein de TENUMERA, une entreprise spécialisée dans le développement web et l'accompagnement à la transformation numérique située à Pau.",
    
    "Ce document a pour objectif de présenter l'entreprise qui m'accueille, son positionnement sur le marché du numérique, son organisation ainsi que ma place au sein de cette structure. Il permettra de mieux comprendre le contexte dans lequel je réalise mes missions et les projets auxquels je participe quotidiennement.",
    
    "TENUMERA, créée en 2020, est la filiale informatique du Groupe Terquem Généalogie. Après avoir présenté l'historique et les activités de TENUMERA, nous détaillerons l'organisation de l'entreprise et les missions du service numérique, avant d'aborder mon rôle et mes contributions en tant qu'alternant développeur web au sein de l'équipe."
]

for para in intro_paragraphs:
    p = doc.add_paragraph(para)
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

# 1. PRÉSENTATION DE L'ENTREPRISE
doc.add_heading('1. Présentation de l\'entreprise', 1)

# 1.1 Cœur de métier
doc.add_heading('1.1 Cœur de métier', 2)

coeur_paragraphs = [
    "TENUMERA est une entreprise spécialisée dans le développement web et dans l'accompagnement à la transformation numérique. L'entreprise aide les organisations à optimiser leurs processus grâce à des solutions numériques sur mesure et à améliorer la satisfaction de leurs utilisateurs.",
    
    "Les principales compétences de TENUMERA se concentrent autour de trois axes stratégiques : le développement web (création de sites internet, d'applications métier et de boutiques en ligne), l'analyse de données (exploitation des indicateurs de performance pour optimiser les décisions) et l'audit numérique (identification des opportunités d'amélioration des processus digitaux)."
]

for para in coeur_paragraphs:
    p = doc.add_paragraph(para)
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

# 1.2 Historique
doc.add_heading('1.2 Historique', 2)

historique_paragraphs = [
    "Pour bien comprendre la création de TENUMERA, il est essentiel de présenter d'abord le Groupe Terquem Généalogie. Le Groupe Terquem Généalogie et les sociétés de généalogie qui le composent sont spécialisés en recherche et représentation d'héritiers. Le groupe compte cinq sociétés et emploie environ 30 salariés répartis sur plusieurs sites.",
    
    "TENUMERA a été créée en 2020 par Monsieur TERQUEM sous le nom GTD (Groupe Terquem Développement). Dès sa création, l'entreprise a été positionnée comme la filiale informatique du Groupe Terquem Généalogie, dirigée par Aurélien POHU en tant que Directeur des Systèmes d'Information & Numérique.",
    
    "Cette création répond à un besoin croissant d'outils numériques spécialisés pour le métier de la généalogie. Avant 2020, le groupe utilisait des solutions informatiques génériques qui ne correspondaient pas parfaitement aux spécificités du secteur. La création de TENUMERA a permis de développer des outils sur mesure adaptés aux processus métier de la généalogie (gestion des dossiers de succession, recherche d'héritiers, traitement des actes d'état civil) tout en offrant ces services à une clientèle externe."
]

for para in historique_paragraphs:
    p = doc.add_paragraph(para)
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

# 1.3 Activités et produits proposés
doc.add_heading('1.3 Activités et produits proposés', 2)

p = doc.add_paragraph("TENUMERA propose une gamme de services numériques variés adaptés aux besoins de ses clients. Les principaux services offerts sont les suivants :")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

doc.add_paragraph()
doc.add_paragraph('Services principaux :', style='Heading 3')

services = [
    ("Développement web", "Création de sites web vitrines, boutiques en ligne et applications web sur mesure adaptées aux besoins métier spécifiques. Cette activité représente environ 40% de l'activité de l'entreprise."),
    ("Audit numérique", "Analyse approfondie des opportunités d'amélioration des processus existants et recommandations stratégiques pour optimiser la transformation numérique."),
    ("Analyse de données", "Suivi, interprétation et visualisation des indicateurs de performance pour optimiser les prises de décision et améliorer l'efficacité opérationnelle."),
    ("Développement mobile", "Solutions responsives et applications mobiles adaptées à tous les supports (smartphones, tablettes) pour assurer une expérience utilisateur optimale."),
    ("Support & Maintenance", "Suivi technique continu, résolution des incidents et évolution des solutions déployées pour garantir leur pérennité."),
    ("Hébergement", "Solutions d'hébergement web optimisées et sécurisées pour assurer la disponibilité et la performance des applications.")
]

for service, description in services:
    p = doc.add_paragraph(style='List Bullet')
    run = p.add_run(f"{service} : ")
    run.bold = True
    p.add_run(description)
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

doc.add_paragraph()
doc.add_paragraph('Réalisations spécifiques :', style='Heading 3')

realisations = [
    ("Intranet du Groupe Terquem", "Système de gestion complet des dossiers généalogiques développé en interne, permettant le suivi des recherches d'héritiers, la gestion des successions et la collaboration entre les différents services du groupe."),
    ("Sites WordPress", "Création de thèmes WordPress sur mesure, adaptés à l'identité visuelle et aux besoins fonctionnels spécifiques de chaque client."),
    ("Scripts de récupération de données", "Développement de solutions automatisées pour la récupération et le traitement de données, avec affichage cartographique interactif utilisant OpenStreetMap."),
    ("Outils métier spécialisés", "Applications web sur mesure pour répondre aux besoins métiers spécifiques, notamment dans le domaine de la généalogie et de la gestion de successions.")
]

for realisation, description in realisations:
    p = doc.add_paragraph(style='List Bullet')
    run = p.add_run(f"{realisation} : ")
    run.bold = True
    p.add_run(description)
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

doc.add_paragraph()
doc.add_paragraph('Technologies et outils maîtrisés :', style='Heading 3')

p = doc.add_paragraph("L'entreprise utilise un ensemble de technologies modernes et éprouvées pour garantir la qualité et la pérennité des solutions développées. Les technologies employées sont les suivantes :")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

techno_categories = [
    ("Développement backend (logique métier et traitement des données)", [
        "PHP : Langage de programmation principal utilisé pour le développement côté serveur",
        "MySQL : Système de gestion de base de données pour le stockage et la manipulation des informations",
        "Apache : Serveur web pour l'hébergement et l'exécution des applications"
    ]),
    ("CMS et plateformes e-commerce (systèmes de gestion de contenu)", [
        "WordPress : Plateforme de gestion de contenu pour les sites web vitrines, avec développement de thèmes personnalisés",
        "PrestaShop et Magento 2 : Solutions e-commerce pour la création et la gestion de boutiques en ligne"
    ]),
    ("Développement frontend (interface utilisateur visible)", [
        "HTML5 : Langage de structuration du contenu des pages web",
        "CSS3 : Langage de mise en forme et de design des pages",
        "JavaScript natif et TypeScript : Langages pour l'interactivité et les fonctionnalités dynamiques des interfaces"
    ]),
    ("Outils et bibliothèques complémentaires", [
        "jQuery : Bibliothèque JavaScript pour simplifier la manipulation du DOM",
        "OpenStreetMap/Leaflet : Outils de cartographie pour l'affichage de données géographiques interactives",
        "Git : Système de gestion de versions pour le travail collaboratif et le suivi des modifications du code"
    ])
]

for category, items in techno_categories:
    p = doc.add_paragraph()
    run = p.add_run(category)
    run.bold = True
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    
    for item in items:
        p = doc.add_paragraph(item, style='List Bullet 2')
        p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

doc.add_page_break()

# 1.4 Implantation géographique
doc.add_heading('1.4 Implantation géographique', 2)

p = doc.add_paragraph("Le siège social de l'entreprise est situé à Pau, en Nouvelle-Aquitaine, à l'adresse suivante :")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

doc.add_paragraph()
p = doc.add_paragraph('14 rue Carrère, BP 90133')
p.alignment = WD_ALIGN_PARAGRAPH.CENTER
p = doc.add_paragraph('64001 Pau Cedex')
p.alignment = WD_ALIGN_PARAGRAPH.CENTER
p = doc.add_paragraph('Nouvelle-Aquitaine, France')
p.alignment = WD_ALIGN_PARAGRAPH.CENTER

doc.add_paragraph()

p = doc.add_paragraph("Cette localisation à Pau permet à TENUMERA de bénéficier d'un écosystème numérique dynamique tout en restant proche de son client principal, le Groupe Terquem Généalogie.")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

# 1.5 Clientèle
doc.add_heading('1.5 Clientèle', 2)

p = doc.add_paragraph("TENUMERA travaille principalement pour deux types de clients complémentaires :")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

doc.add_paragraph()
p = doc.add_paragraph('Clientèle interne :', style='Heading 3')

p = doc.add_paragraph("Le Groupe Terquem Généalogie constitue le client principal et représente environ 70% de l'activité de TENUMERA. Cette relation privilégiée permet de bien comprendre les besoins spécifiques du secteur de la généalogie et de développer des outils parfaitement adaptés aux processus métier : gestion des dossiers de succession, recherche d'héritiers, traitement et analyse des actes d'état civil, suivi des démarches administratives.")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

doc.add_paragraph()
p = doc.add_paragraph('Clientèle externe :', style='Heading 3')

p = doc.add_paragraph("L'entreprise travaille également avec des clients externes variés qui représentent environ 30% de l'activité. Cette clientèle comprend notamment des associations locales, des PME de la région Nouvelle-Aquitaine et diverses structures ayant besoin d'accompagnement pour leur transformation numérique.")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

doc.add_paragraph()
p = doc.add_paragraph('Secteurs d\'intervention :', style='Heading 3')

p = doc.add_paragraph("TENUMERA intervient dans plusieurs domaines d'activité variés. Les principaux secteurs sont les suivants :")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

secteurs = [
    "E-commerce : Développement de boutiques en ligne et solutions de vente sur internet",
    "Services numériques (ESN) : Accompagnement d'entreprises de services numériques dans leurs projets",
    "Événementiel : Solutions web pour la gestion d'événements et la billetterie en ligne",
    "E-commerce dans le secteur sportif : Boutiques en ligne spécialisées dans la vente d'articles et d'équipements sportifs",
    "Logistique : Applications web pour l'optimisation des processus logistiques"
]

for secteur in secteurs:
    p = doc.add_paragraph(secteur, style='List Bullet')
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

doc.add_page_break()

# 1.6 Organigramme général et du service
doc.add_heading('1.6 Organigramme général et du service', 2)

p = doc.add_paragraph("TENUMERA dispose d'une structure organisationnelle simple et efficace, ne comprenant que deux personnes, ce qui favorise la réactivité et la proximité avec les clients :")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

doc.add_paragraph()
p = doc.add_paragraph('Direction :', style='Heading 3')

p = doc.add_paragraph("Aurélien POHU occupe le poste de Directeur des Systèmes d'Information & Numérique. Il assure à la fois la direction stratégique de l'entreprise et participe activement au développement des projets. Son rôle comprend la gestion de la relation client, le pilotage des projets, l'architecture des solutions techniques et le développement web.")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

doc.add_paragraph()
p = doc.add_paragraph('Équipe de développement :', style='Heading 3')

p = doc.add_paragraph("Mathis VALLIER, alternant développeur web (moi-même), travaille sous la supervision d'Aurélien POHU sur divers projets de développement web, en apportant un soutien technique sur les missions de développement, de maintenance et d'évolution des applications.")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

# 2. MISSIONS DU SERVICE NUMÉRIQUE
doc.add_heading('2. Missions du service numérique', 1)

p = doc.add_paragraph("Le service numérique de TENUMERA remplit plusieurs missions complémentaires qui assurent le développement et la pérennité de l'activité de l'entreprise.")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

# 2.1 Missions pour le Groupe Terquem Généalogie
doc.add_heading('2.1 Missions pour le Groupe Terquem Généalogie', 2)

p = doc.add_paragraph("Les missions internes constituent la majeure partie de l'activité de TENUMERA (environ 70%). Les principales missions réalisées pour le groupe sont les suivantes :")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

missions_internes = [
    "Développement et maintenance des systèmes d'information internes permettant la gestion quotidienne des activités du groupe",
    "Création d'outils métier spécialisés adaptés aux besoins spécifiques de la généalogie (recherche d'héritiers, gestion des successions, traitement des actes)",
    "Support technique continu et évolution des solutions existantes pour répondre aux nouveaux besoins",
    "Gestion et amélioration du système Intranet de traitement des dossiers généalogiques",
    "Optimisation des processus de travail par le numérique pour gagner en efficacité",
    "Formation des utilisateurs aux outils développés et accompagnement dans leur prise en main"
]

for mission in missions_internes:
    p = doc.add_paragraph(mission, style='List Bullet')
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

# 2.2 Missions pour la clientèle externe
doc.add_heading('2.2 Missions pour la clientèle externe', 2)

p = doc.add_paragraph("Le développement d'une activité vers la clientèle externe complète l'offre de services de l'entreprise et représente environ 30% de l'activité. Les principales missions pour les clients externes sont les suivantes :")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

missions_externes = [
    "Accompagnement stratégique dans les projets de transformation numérique des organisations",
    "Développement de sites web vitrines pour présenter l'activité et les services des clients",
    "Création de boutiques en ligne et solutions e-commerce complètes (catalogue, paiement, gestion des commandes)",
    "Conseil et audit des besoins numériques pour identifier les opportunités d'amélioration",
    "Support technique et assistance continue aux utilisateurs des solutions déployées"
]

for mission in missions_externes:
    p = doc.add_paragraph(mission, style='List Bullet')
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

# 2.3 Méthodologie de travail
doc.add_heading('2.3 Méthodologie de travail', 2)

methodo_paragraphs = [
    "Le service adopte une approche agile dans la gestion de ses projets, permettant de s'adapter aux besoins changeants des clients et d'assurer une livraison progressive des fonctionnalités. Cette méthodologie favorise les échanges réguliers avec les clients et permet d'ajuster le développement en fonction des retours utilisateurs.",
    
    "Chaque projet fait l'objet d'une phase d'analyse approfondie avant le début du développement. Cette étape cruciale permet de bien comprendre les besoins, d'identifier les contraintes techniques et fonctionnelles, et de proposer une solution parfaitement adaptée aux attentes du client. La documentation des développements et le suivi rigoureux des projets garantissent la qualité et la maintenabilité des solutions livrées."
]

for para in methodo_paragraphs:
    p = doc.add_paragraph(para)
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

doc.add_page_break()

# 3. MON RÔLE ET MES MISSIONS PENDANT L'ALTERNANCE
doc.add_heading('3. Mon rôle et mes missions pendant l\'alternance', 1)

# 3.1 Mon positionnement
doc.add_heading('3.1 Mon positionnement', 2)

positionnement_paragraphs = [
    "En tant qu'alternant développeur web chez TENUMERA, j'évolue sous la supervision directe d'Aurélien POHU dans le cadre d'un contrat d'alternance d'une durée de 2 ans. Mon rôle consiste à participer activement au développement des projets, principalement pour les besoins internes du Groupe Terquem Généalogie, tout en développant progressivement mes compétences techniques et mon autonomie professionnelle.",
    
    "Cette position me permet de bénéficier d'un accompagnement personnalisé et d'une implication concrète dans des projets variés, allant du développement de sites web vitrines à la création d'applications métier complexes."
]

for para in positionnement_paragraphs:
    p = doc.add_paragraph(para)
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

doc.add_paragraph()
p = doc.add_paragraph("Les missions qui me sont confiées sont les suivantes :")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

missions_principales = [
    "Développement de sites web WordPress avec création de thèmes personnalisés adaptés à l'identité des clients",
    "Création de scripts PHP pour l'automatisation de tâches et la récupération de données depuis diverses sources",
    "Intégration de solutions cartographiques interactives (OpenStreetMap, Leaflet) pour la visualisation de données géographiques",
    "Développement de boutiques en ligne PrestaShop avec configuration du catalogue produits et des systèmes de commande",
    "Maintenance et évolution des solutions existantes pour corriger les anomalies et ajouter de nouvelles fonctionnalités",
    "Tests et débogage des applications pour garantir leur bon fonctionnement",
    "Documentation technique des développements réalisés pour faciliter la maintenance future"
]

for mission in missions_principales:
    p = doc.add_paragraph(mission, style='List Bullet')
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

# 3.2 Missions réalisées
doc.add_heading('3.2 Missions réalisées', 2)

p = doc.add_paragraph("Durant mon alternance, j'ai eu l'opportunité de travailler sur plusieurs projets concrets qui m'ont permis de mettre en pratique mes compétences techniques et de progresser dans mon apprentissage. Voici les principaux projets auxquels j'ai contribué :")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

doc.add_paragraph()
doc.add_paragraph('Projet 1 : Site WordPress CGOI Transactions', style='Heading 3')

p = doc.add_paragraph("Client : CGOI Transactions, agence immobilière spécialisée dans la vente et la location de biens immobiliers.")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

p = doc.add_paragraph("Création d'un site vitrine complet pour présenter les services de l'agence immobilière. Les principales réalisations de ce projet comprennent :")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

projet1_items = [
    "Développement d'un thème WordPress personnalisé respectant la charte graphique du client",
    "Création d'un plugin WordPress sur mesure pour gérer les fonctionnalités spécifiques de l'agence",
    "Mise en place d'un système de gestion de contenu intuitif permettant au client de mettre à jour facilement les annonces immobilières",
    "Optimisation des performances et du référencement naturel (SEO) du site"
]

for item in projet1_items:
    p = doc.add_paragraph(item, style='List Bullet')
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

doc.add_paragraph()
doc.add_paragraph('Projet 2 : Scripts de récupération et affichage cartographique', style='Heading 3')

p = doc.add_paragraph("Client : Usage interne pour le Groupe Terquem Généalogie et diverses structures nécessitant des solutions de visualisation de données géographiques.")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

p = doc.add_paragraph("Développement d'une solution technique complète pour la collecte et la visualisation de données géographiques. Le projet comprenait les éléments suivants :")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

projet2_items = [
    "Création de scripts PHP pour la récupération automatique de données depuis différents sites web et bases de données",
    "Traitement et mise en forme des données collectées pour assurer leur cohérence et leur exploitabilité",
    "Développement d'une interface d'affichage cartographique dynamique utilisant OpenStreetMap et la bibliothèque Leaflet",
    "Création d'une interface utilisateur interactive permettant de filtrer et d'explorer les données affichées sur la carte"
]

for item in projet2_items:
    p = doc.add_paragraph(item, style='List Bullet')
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

doc.add_paragraph()
doc.add_paragraph('Projet 3 : Boutique PrestaShop (en cours)', style='Heading 3')

p = doc.add_paragraph("Client : Usage interne pour le Groupe Terquem Généalogie.")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

p = doc.add_paragraph("Actuellement en cours de développement, cette boutique en ligne servira à la gestion des commandes internes de fournitures et de services pour le Groupe Terquem. Ce projet me permet d'approfondir mes compétences en e-commerce et comprend les étapes suivantes :")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

projet3_items = [
    "Rédaction d'un cahier des charges fonctionnel et métier détaillant les besoins et les spécifications techniques",
    "Installation et configuration de la plateforme PrestaShop sur le serveur",
    "Configuration du catalogue produits avec création des catégories et importation des articles",
    "Mise en place du système de commande avec gestion du panier et du processus de validation",
    "Gestion des utilisateurs et configuration des permissions d'accès selon les rôles"
]

for item in projet3_items:
    p = doc.add_paragraph(item, style='List Bullet')
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

doc.add_page_break()

# 3.3 Compétences techniques développées
doc.add_heading('3.3 Compétences techniques développées', 2)

p = doc.add_paragraph("Au cours de mon alternance chez TENUMERA, j'ai pu développer et approfondir de nombreuses compétences techniques essentielles pour un développeur web. Les principales compétences acquises sont les suivantes :")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

doc.add_paragraph()

competences_categories = [
    ("Langages de programmation", [
        "PHP (niveau intermédiaire) : Développement backend, création de scripts et manipulation de données",
        "JavaScript natif : Interactivité des interfaces et manipulations DOM",
        "HTML5 : Structuration sémantique des pages web",
        "CSS3 : Mise en forme, responsive design et animations",
        "SQL : Requêtes, optimisation et modélisation de bases de données"
    ]),
    ("CMS et plateformes e-commerce", [
        "WordPress : Création de thèmes personnalisés et développement de plugins sur mesure",
        "PrestaShop : Configuration de boutiques en ligne et personnalisation des fonctionnalités"
    ]),
    ("Frameworks, bibliothèques et outils", [
        "jQuery : Simplification des manipulations JavaScript et gestion d'événements",
        "Leaflet et OpenStreetMap : Intégration de cartes interactives et visualisation de données géographiques",
        "Git : Gestion de versions, travail collaboratif et suivi des modifications"
    ]),
    ("Bases de données et serveurs", [
        "MySQL : Conception de schémas de bases de données, requêtes complexes et optimisation des performances",
        "Apache : Configuration d'environnements de développement et déploiement d'applications web"
    ]),
    ("Outils de développement", [
        "VSCode : Environnement de développement intégré avec extensions pour PHP et JavaScript",
        "PhpMyAdmin : Gestion et administration de bases de données MySQL",
        "Outils de debug : Analyse et résolution de problèmes techniques",
        "JIRA : Suivi de projets, gestion des tâches et organisation du travail en équipe"
    ])
]

for category, competences in competences_categories:
    p = doc.add_paragraph()
    run = p.add_run(category + ' :')
    run.bold = True
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    
    for competence in competences:
        p = doc.add_paragraph(competence, style='List Bullet 2')
        p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

doc.add_paragraph()

p = doc.add_paragraph("Au-delà de ces compétences techniques, j'ai surtout développé des compétences transversales essentielles dans le monde professionnel. J'ai appris à communiquer efficacement avec des clients qui n'ont pas de connaissances techniques, en vulgarisant les concepts informatiques et en expliquant clairement les choix techniques. J'ai également acquis de bonnes pratiques en matière de documentation du code, ce qui facilite la maintenance et le travail collaboratif. Enfin, j'ai développé une méthodologie rigoureuse de débogage, permettant d'identifier et de résoudre systématiquement les problèmes techniques rencontrés.")
p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

doc.add_page_break()

# CONCLUSION
doc.add_heading('Conclusion', 1)

conclusion_paragraphs = [
    "Mon alternance chez TENUMERA représente une opportunité exceptionnelle de développer mes compétences dans un environnement professionnel stimulant et formateur. La structure réduite de l'entreprise, composée de seulement deux personnes, favorise un accompagnement personnalisé et une implication concrète dans des projets diversifiés, allant du développement web classique aux solutions métier complexes.",
    
    "Travailler à la fois pour le Groupe Terquem Généalogie, client interne principal, et pour des clients externes variés me permet d'appréhender différents types de besoins et de projets. Cette diversité m'enrichit considérablement et me donne une vision globale des enjeux du développement web dans le secteur de la généalogie et au-delà.",
    
    "Les missions qui me sont confiées me permettent de mettre en pratique quotidiennement les connaissances théoriques acquises au CESI tout en développant de nouvelles compétences techniques et relationnelles. Chaque projet est une occasion d'apprendre de nouvelles technologies, de résoudre des problèmes concrets et de progresser dans mon autonomie professionnelle.",
    
    "Au-delà des aspects purement techniques, cette expérience me permet de comprendre les réalités concrètes du monde professionnel. J'apprends à gérer mon temps efficacement, à communiquer clairement avec les utilisateurs finaux, à documenter rigoureusement mes développements et à travailler en collaboration étroite avec mon tuteur. Ces compétences transversales sont tout aussi importantes que les compétences techniques dans la réussite d'un projet.",
    
    "Cette alternance constitue un véritable tremplin pour ma future carrière professionnelle dans le développement web et l'accompagnement à la transformation numérique des entreprises. Elle me prépare progressivement aux responsabilités et aux exigences d'un développeur web confirmé, capable de concevoir, développer et maintenir des solutions numériques de qualité professionnelle."
]

for para in conclusion_paragraphs:
    p = doc.add_paragraph(para)
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

# Sauvegarder le document
doc.save('C:\\Workspace\\Vino\\Mathis_Vallier_Presentation_entreprise_corrigee.docx')
print("Document créé avec succès!")
