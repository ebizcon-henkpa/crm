export type UserRole = 'Administrator' | 'Berater' | 'Assistenz';
export type ContactVisibility = 'OwnOnly' | 'Team' | 'All';
export type PersonType = 'Kandidat' | 'Ansprechpartner';
export type ConsentStatus = 'Pending' | 'Granted' | 'Denied' | 'Expired';
export type CompanyType = 'Kunde' | 'Interessent';
export type JobRequestStatus = 'Open' | 'InProgress' | 'OnHold' | 'Filled' | 'Cancelled';
export type CandidateStatus = 'Suggested' | 'Contacted' | 'Interested' | 'Interview' | 'Offered' | 'Hired' | 'Rejected' | 'Withdrawn';
export type CommunicationType = 'Email' | 'Phone' | 'Meeting' | 'Note';
export type CommunicationDirection = 'Inbound' | 'Outbound';
export type DocumentType = 'Vertrag' | 'Angebot' | 'Rechnung' | 'Lebenslauf' | 'Zeugnis' | 'Sonstiges';

export interface User {
	id: string;
	email: string;
	firstName: string;
	lastName: string;
	role: UserRole;
	visibility: ContactVisibility;
	teamId?: string;
	teamName?: string;
	isActive: boolean;
	createdAt: string;
}

export interface Team {
	id: string;
	name: string;
	memberCount: number;
	createdAt: string;
}

export interface Person {
	id: string;
	email: string;
	firstName: string;
	lastName: string;
	phone?: string;
	mobile?: string;
	position?: string;
	type: PersonType;
	companyId?: string;
	companyName?: string;
	responsibleUserId: string;
	responsibleUserName?: string;
	consentStatus: ConsentStatus;
	consentRequestedAt?: string;
	consentGrantedAt?: string;
	consentMethod?: string;
	canBeContacted: boolean;
	notes?: string;
	linkedInUrl?: string;
	xingUrl?: string;
	createdAt: string;
	updatedAt: string;
	tags: string[];
}

export interface PersonListItem {
	id: string;
	email: string;
	fullName: string;
	position?: string;
	type: PersonType;
	companyName?: string;
	consentStatus: ConsentStatus;
	canBeContacted: boolean;
	createdAt: string;
}

export interface Company {
	id: string;
	name: string;
	type: CompanyType;
	street?: string;
	city?: string;
	postalCode?: string;
	country?: string;
	phone?: string;
	email?: string;
	website?: string;
	industry?: string;
	employeeCount?: number;
	responsibleUserId: string;
	responsibleUserName?: string;
	sharePointFolderUrl?: string;
	notes?: string;
	createdAt: string;
	updatedAt: string;
	contactCount: number;
	openJobRequestCount: number;
}

export interface CompanyListItem {
	id: string;
	name: string;
	type: CompanyType;
	city?: string;
	industry?: string;
	responsibleUserName?: string;
	contactCount: number;
	openJobRequestCount: number;
	createdAt: string;
}

export interface JobRequest {
	id: string;
	title: string;
	description?: string;
	companyId: string;
	companyName?: string;
	responsibleUserId: string;
	responsibleUserName?: string;
	status: JobRequestStatus;
	location?: string;
	remoteAllowed: boolean;
	salaryMin?: number;
	salaryMax?: number;
	requirements?: string;
	benefits?: string;
	startDate?: string;
	deadline?: string;
	positionsCount?: number;
	notes?: string;
	createdAt: string;
	updatedAt: string;
	candidateCount: number;
}

export interface JobRequestListItem {
	id: string;
	title: string;
	companyName?: string;
	status: JobRequestStatus;
	location?: string;
	deadline?: string;
	candidateCount: number;
	createdAt: string;
}

export interface JobRequestCandidate {
	id: string;
	jobRequestId: string;
	personId: string;
	personName?: string;
	personEmail?: string;
	status: CandidateStatus;
	notes?: string;
	matchScore?: number;
	createdAt: string;
}

export interface Communication {
	id: string;
	type: CommunicationType;
	direction: CommunicationDirection;
	subject: string;
	body?: string;
	personId?: string;
	personName?: string;
	companyId?: string;
	companyName?: string;
	jobRequestId?: string;
	jobRequestTitle?: string;
	createdByUserId: string;
	createdByUserName?: string;
	outlookMessageId?: string;
	communicationDate: string;
	createdAt: string;
	attachments: Attachment[];
}

export interface CommunicationListItem {
	id: string;
	type: CommunicationType;
	direction: CommunicationDirection;
	subject: string;
	personName?: string;
	companyName?: string;
	createdByUserName?: string;
	communicationDate: string;
}

export interface Attachment {
	id: string;
	fileName: string;
	sharePointUrl?: string;
	fileSize?: number;
	contentType?: string;
}

export interface Document {
	id: string;
	name: string;
	type: DocumentType;
	companyId?: string;
	companyName?: string;
	personId?: string;
	personName?: string;
	sharePointUrl: string;
	sharePointItemId?: string;
	description?: string;
	documentDate?: string;
	amount?: number;
	createdByUserId: string;
	createdByUserName?: string;
	createdAt: string;
}

export interface DocumentListItem {
	id: string;
	name: string;
	type: DocumentType;
	companyName?: string;
	personName?: string;
	sharePointUrl?: string;
	documentDate?: string;
	amount?: number;
	createdAt: string;
}

export interface LoginRequest {
	email: string;
	password: string;
}

export interface LoginResponse {
	token: string;
	user: User;
}

export interface CreatePersonRequest {
	email: string;
	firstName: string;
	lastName: string;
	phone?: string;
	mobile?: string;
	position?: string;
	type: PersonType;
	companyId?: string;
	responsibleUserId?: string;
	notes?: string;
	linkedInUrl?: string;
	xingUrl?: string;
	tags?: string[];
}

export interface CreateCompanyRequest {
	name: string;
	type?: CompanyType;
	street?: string;
	city?: string;
	postalCode?: string;
	country?: string;
	phone?: string;
	email?: string;
	website?: string;
	industry?: string;
	employeeCount?: number;
	responsibleUserId?: string;
	sharePointFolderUrl?: string;
	notes?: string;
}

export interface CreateJobRequestRequest {
	title: string;
	description?: string;
	companyId: string;
	responsibleUserId?: string;
	location?: string;
	remoteAllowed?: boolean;
	salaryMin?: number;
	salaryMax?: number;
	requirements?: string;
	benefits?: string;
	startDate?: string;
	deadline?: string;
	positionsCount?: number;
	notes?: string;
}

export interface CreateCommunicationRequest {
	type: CommunicationType;
	direction: CommunicationDirection;
	subject: string;
	body?: string;
	personId?: string;
	companyId?: string;
	jobRequestId?: string;
	communicationDate?: string;
}
